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
    /// Crosshair for HUD.
    /// </summary>
    public class HUDCrosshair : BaseScreenComponent
    {
        const string defaultCrosshairFilename = "Crosshair";
        const string customBlockShieldResource = "Blocking/CrosshairShield";

        public Vector2 crosshairSize;

        public Texture2D CrosshairTexture;
        public Texture2D BlockShieldTexture;
        public float CrosshairScale = 1.0f;
        public bool DrawBaseCrosshair = true;

        Color32 shieldBlockTint = new Color32(150, 218, 255, 235);
        Color32 weaponBlockTint = new Color32(236, 192, 92, 225);
        Color32 guardBreakTint = new Color32(220, 50, 50, 235);

        public HUDCrosshair()
            : base()
        {
            HorizontalAlignment = HorizontalAlignment.Center;
            VerticalAlignment = VerticalAlignment.Middle;
            LoadAssets();
        }

        public override void Update()
        {
            if (CrosshairTexture && Enabled)
            {
                BackgroundTexture = CrosshairTexture;
                Size = crosshairSize * CrosshairScale;

                // Adjust crosshair position when large HUD is docked to match new viewport size
                if (DaggerfallUI.Instance.DaggerfallHUD != null &&
                    DaggerfallUnity.Settings.LargeHUD &&
                    DaggerfallUnity.Settings.LargeHUDDocked)
                {
                    VerticalAlignment = VerticalAlignment.None;
                    HUDLarge largeHUD = DaggerfallUI.Instance.DaggerfallHUD.LargeHUD;
                    float y = (Screen.height - largeHUD.ScreenHeight - crosshairSize.y) / 2;
                    Position = new Vector2(0, y);
                }
                else
                {
                    VerticalAlignment = VerticalAlignment.Middle;
                }

                base.Update();
            }
        }

        public override void Draw()
        {
            // Do not draw crosshair when cursor is active - i.e. player is now using mouse to point and click not crosshair target
            if (GameManager.Instance.PlayerMouseLook.cursorActive)
                return;

            WeaponManager weaponManager = GameManager.Instance.WeaponManager;
            bool showBlockIcon = weaponManager != null && (weaponManager.IsBlocking || (weaponManager.IsGuardBroken && weaponManager.BlockImpactFlash > 0f));

            if (DrawBaseCrosshair)
                base.Draw();

            if (showBlockIcon && BlockShieldTexture)
            {
                Rect crosshairRect = Rectangle;
                float impactPunch = 1f + weaponManager.BlockImpactFlash * 0.22f;
                float sizeMultiplier = weaponManager.HoldingShield ? 2.15f : 1.85f;
                float baseDim = Mathf.Max(crosshairRect.width, crosshairRect.height, 26f);
                float iconHeight = baseDim * sizeMultiplier * impactPunch;
                float aspect = (float)BlockShieldTexture.width / BlockShieldTexture.height;
                float iconWidth = iconHeight * aspect;

                Rect iconRect = new Rect(
                    crosshairRect.center.x - iconWidth * 0.5f,
                    crosshairRect.center.y - iconHeight * 0.5f,
                    iconWidth,
                    iconHeight);

                Color tint;
                if (weaponManager.IsGuardBroken)
                    tint = guardBreakTint;
                else
                    tint = weaponManager.HoldingShield ? (Color)shieldBlockTint : (Color)weaponBlockTint;

                if (weaponManager.BlockImpactFlash > 0f && !weaponManager.IsGuardBroken)
                    tint = Color.Lerp(tint, Color.white, weaponManager.BlockImpactFlash * 0.8f);

                DaggerfallUI.DrawTextureWithTexCoords(iconRect, BlockShieldTexture, new Rect(0, 0, 1, 1), true, tint);
            }
        }

        void LoadAssets()
        {
            CrosshairTexture = DaggerfallUI.GetTextureFromResources(defaultCrosshairFilename, out crosshairSize);
            BlockShieldTexture = Resources.Load<Texture2D>(customBlockShieldResource);
            if (BlockShieldTexture == null)
                BlockShieldTexture = CreateDefaultBlockShieldTexture();
        }

        Texture2D CreateDefaultBlockShieldTexture()
        {
            // 15x17 crisp retro heater-shield outline with subtle translucent center
            // O = dark outline, # = bright rim, . = translucent interior, space = transparent
            string[] rows = new string[]
            {
                "   OOOOOOOOO   ",
                " OO#########OO ",
                "O##.........##O",
                "O#...........#O",
                "O#...........#O",
                "O#...........#O",
                "O#...........#O",
                "O#...........#O",
                "O#...........#O",
                "O#...........#O",
                " O#.........#O ",
                " O#.........#O ",
                "  O#.......#O  ",
                "   O#.....#O   ",
                "    O#...#O    ",
                "     OO#OO     ",
                "       O       ",
            };

            int height = rows.Length;
            int width = rows[0].Length;
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;

            Color32 clear = new Color32(0, 0, 0, 0);
            Color32 outline = new Color32(16, 16, 16, 220);
            Color32 rim = new Color32(255, 255, 255, 255);
            Color32 interior = new Color32(255, 255, 255, 42);

            Color32[] pixels = new Color32[width * height];
            for (int row = 0; row < height; row++)
            {
                // Texture2D y=0 is bottom, so flip row index
                int y = (height - 1) - row;
                string line = rows[row];
                for (int x = 0; x < width; x++)
                {
                    char c = line[x];
                    Color32 color;
                    switch (c)
                    {
                        case 'O': color = outline; break;
                        case '#': color = rim; break;
                        case '.': color = interior; break;
                        default: color = clear; break;
                    }
                    pixels[y * width + x] = color;
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            return tex;
        }
    }
}