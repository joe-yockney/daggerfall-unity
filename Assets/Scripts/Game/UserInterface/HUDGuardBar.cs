// Project:         Daggerfall Unity
// Copyright:       Copyright (C) 2009-2023 Daggerfall Workshop
// Web Site:        http://www.dfworkshop.net
// License:         MIT License (http://www.opensource.org/licenses/mit-license.php)
// Source Code:     https://github.com/Interkarma/daggerfall-unity
// Original Author: Gavin Clayton (interkarma@dfworkshop.net)
// Contributors:
//
// Notes:
//

using UnityEngine;

namespace DaggerfallWorkshop.Game.UserInterface
{
    /// <summary>
    /// Displays the player's Guard Energy bar for active blocking.
    /// Automatically repositions above Large HUD when enabled and hides when sheathed at full energy.
    /// </summary>
    public class HUDGuardBar : Panel
    {
        const float nativeBarWidth = 76f;
        const float nativeBarHeight = 5f;
        const float nativeBorderThickness = 1f;
        const float nativeBottomMargin = 14f;

        Texture2D solidTexture;

        Color borderColor = new Color(0.06f, 0.06f, 0.06f, 0.9f);
        Color backgroundColor = new Color(0.14f, 0.12f, 0.10f, 0.78f);
        Color weaponGuardColor = new Color32(226, 176, 58, 255);
        Color shieldGuardColor = new Color32(94, 188, 232, 255);
        Color activeBlockHighlight = new Color32(255, 240, 185, 255);
        Color guardBrokenColor = new Color32(204, 38, 38, 255);

        public Vector2? CustomGuardBarPosition { get; set; }
        public Vector2? CustomGuardBarSize { get; set; }

        public HUDGuardBar()
            : base()
        {
            BackgroundColor = Color.clear;
        }

        public override void Draw()
        {
            if (!Enabled)
                return;

            WeaponManager weaponManager = GameManager.Instance.WeaponManager;
            if (weaponManager == null)
                return;

            // Hide bar while weapons are sheathed and guard energy is full
            bool shouldShow = weaponManager.IsBlocking
                || weaponManager.IsGuardBroken
                || weaponManager.GuardEnergyRatio < 0.999f
                || !weaponManager.Sheathed;

            if (!shouldShow)
                return;

            if (!solidTexture)
                solidTexture = DaggerfallUI.CreateSolidTexture(Color.white, 8);

            base.Draw();

            Rect screenRect = (Parent != null) ? Parent.Rectangle : new Rect(0, 0, Screen.width, Screen.height);
            float scaleX = Mathf.Max(1f, Scale.x);
            float scaleY = Mathf.Max(1f, Scale.y);

            float width = (CustomGuardBarSize != null) ? CustomGuardBarSize.Value.x : Mathf.Round(nativeBarWidth * scaleX);
            float height = (CustomGuardBarSize != null) ? CustomGuardBarSize.Value.y : Mathf.Round(nativeBarHeight * scaleY);
            float border = Mathf.Max(1f, Mathf.Round(nativeBorderThickness * Mathf.Min(scaleX, scaleY)));

            float largeHudHeight = 0f;
            if (DaggerfallUI.Instance.DaggerfallHUD != null && DaggerfallUnity.Settings.LargeHUD)
                largeHudHeight = DaggerfallUI.Instance.DaggerfallHUD.LargeHUD.ScreenHeight;

            float x = (CustomGuardBarPosition != null)
                ? CustomGuardBarPosition.Value.x
                : Mathf.Round(screenRect.x + (screenRect.width - width) * 0.5f);

            float y = (CustomGuardBarPosition != null)
                ? CustomGuardBarPosition.Value.y
                : Mathf.Round(screenRect.y + screenRect.height - largeHudHeight - height - nativeBottomMargin * scaleY);

            Rect outerRect = new Rect(x - border, y - border, width + border * 2f, height + border * 2f);
            Rect innerRect = new Rect(x, y, width, height);

            float fillRatio = Mathf.Clamp01(weaponManager.GuardEnergyRatio);
            float fillWidth = Mathf.Round(width * fillRatio);
            Rect fillRect = new Rect(x, y, fillWidth, height);

            // Pick fill color based on blocking equipment, guard break, and hit flash
            Color fillColor = weaponManager.HoldingShield ? shieldGuardColor : weaponGuardColor;
            if (weaponManager.IsGuardBroken)
            {
                float pulse = 0.65f + 0.35f * Mathf.Sin(Time.unscaledTime * 16f);
                fillColor = Color.Lerp(backgroundColor, guardBrokenColor, pulse);
                // Show a subtle pulsing crimson bar across the trough when broken at 0 energy
                if (fillWidth < 2f)
                    fillRect.width = width;
            }
            else if (weaponManager.IsBlocking)
            {
                fillColor = Color.Lerp(fillColor, activeBlockHighlight, 0.25f);
            }

            if (weaponManager.BlockImpactFlash > 0f)
                fillColor = Color.Lerp(fillColor, Color.white, weaponManager.BlockImpactFlash * 0.75f);

            Rect unitRect = new Rect(0, 0, 1, 1);
            DaggerfallUI.DrawTextureWithTexCoords(outerRect, solidTexture, unitRect, true, borderColor);
            DaggerfallUI.DrawTextureWithTexCoords(innerRect, solidTexture, unitRect, true, backgroundColor);
            if (fillRect.width > 0f)
                DaggerfallUI.DrawTextureWithTexCoords(fillRect, solidTexture, unitRect, true, fillColor);
        }
    }
}
