using System.Numerics;
using Fabrick.ENGINE.DEBUG;
using Fabrick.ENGINE.RENDERER;
using SDL3;

namespace Fabrick.ENGINE.ENTITY
{
    public partial class FABRICK_ENTITY
    {
        public List<string> SpriteTextureList = new(); 
        public Dictionary<string, string> SpriteLayer = new(); // SpriteLayer Name, Texture Address from TEXTURE_MANAGER
        private bool UnloadSpriteTextureWhenEntityRemoved = true;
        private string EntityTextureCategory = "EntityTexture";
        private string EntitySpriteLayerCategory = "SpriteLayer";
        private string EntitySpriteAnimationCategory = "SpriteAnimation";

        private bool TryAgainCreateRenderLayer = false;
        
        public void SPRITE_AssignTexture(string TextureName, string FileName, string Category)
        {
            FABRICK_DEBUG.Log($"[FABRICK_ENTITY : {this.Name}] Assigning Texture: {TextureName}, FileName: {FileName}, Category: {Category}");

            string FinalCategory = Category + EntityTextureCategory + this.Name + Convert.ToString(EntityOrder);
            if (SpriteTextureList.Contains(SPRITE_SHEET_MANAGER.GetSpriteTextureName(TextureName, FinalCategory)))
            {
                return;
            }
            SPRITE_SHEET_MANAGER.AssignTextureSpriteSheet(TextureName, FinalCategory, Category, FileName);
            SpriteTextureList.Add(SPRITE_SHEET_MANAGER.GetSpriteTextureName(TextureName, FinalCategory));
        }
        public string SPRITE_GetTextureName(string TextureName, string Category)
        {
            string FinalCategory = Category + EntityTextureCategory + this.Name + Convert.ToString(EntityOrder);
            return SPRITE_SHEET_MANAGER.GetSpriteTextureName(TextureName, FinalCategory);
        }
        public bool SPRITE_IsTextureAvailable(string TextureName, string Category)
        {
            string FinalCategory = Category + EntityTextureCategory + this.Name + Convert.ToString(EntityOrder);
            if (SpriteTextureList.Contains(SPRITE_SHEET_MANAGER.GetSpriteTextureName(TextureName, FinalCategory)))
            {
                return true;
            }
            return false;
        }
        public void SPRITE_CreateSprite(string SpriteName, string SpriteCategory, string TextureName, string TextureCategory, SPRITE_COOR_DATA CoorData)
        {
            FABRICK_DEBUG.Log($"[FABRICK_ENTITY : {this.Name}] Creating Sprite: {SpriteName}, Category: {SpriteCategory}, Texture: {TextureName}, CoorData: Pos({CoorData.Pos}), Size({CoorData.Size})");

            string FinalSpriteCategory = SpriteCategory + EntityTextureCategory + this.Name + Convert.ToString(EntityOrder);
            string FinalTextureCategory = TextureCategory + EntityTextureCategory + this.Name + Convert.ToString(EntityOrder);
            string FinalTextureName = SPRITE_SHEET_MANAGER.GetSpriteTextureName(TextureName, FinalTextureCategory);
            if (!FABRICK_TEXTURE_MANAGER.TextureDataList.ContainsKey(FinalTextureName))
            {
                FABRICK_DEBUG.Log($"[FABRICK_ENTITY : {this.Name}] Cannot Create Sprite, Cus Texture: {FinalTextureName} didn't exist!");
                return;
            }
            if (CoorData.Pos == Vector2.Zero && CoorData.Size == Vector2.Zero)
            {
                SDL.FRect SRC = FABRICK_TEXTURE_MANAGER.TextureDataList[SPRITE_GetTextureName(TextureName, FinalTextureCategory)].SRC;
                SPRITE_SHEET_MANAGER.CreateSpriteSheet(SpriteName, FinalSpriteCategory, TextureName, FinalTextureCategory, Vector2.Zero, new Vector2(SRC.W, SRC.H));
                return;
            }
            SPRITE_SHEET_MANAGER.CreateSpriteSheet(SpriteName, FinalSpriteCategory, TextureName, FinalTextureCategory, CoorData.Pos, CoorData.Size);
        }
        public void SPRITE_CreateSpriteBatch(string SpriteName, string SpriteCategory, string TextureName, string TextureCategory, int Width, int Height, int Rows, int Columns)
        {
            for (int i = 0; i < Columns; i++)
            {
                for (int j = 0; j < Rows; j++)
                {
                    //FABRICK_DEBUG.Log($"[FABRICK_ENTITY : {this.Name}] Craeting Row: {j}, Column: {i} for Sprite: {SpriteName + "_" + i + "_" + j}, Category: {SpriteCategory}, Texture: {TextureName}, CoorData: Pos({new Vector2(i * Width, j * Height)}), Size({new Vector2(Width, Height)})");
                    Vector2 Pos = new Vector2(j * Width, i * Height);
                    Vector2 Size = new Vector2(Width, Height);
                    SPRITE_CreateSprite(SpriteName + "_" + Convert.ToString(j) + "_" + Convert.ToString(i), SpriteCategory, TextureName, TextureCategory, new SPRITE_COOR_DATA(Pos, Size));
                    // FABRICK_DEBUG.Log($"[FABRICK_ENTITY : {this.Name}] Created Sprite: {SpriteName + "_" + j + "_" + i}, Category: {SpriteCategory}, Texture: {TextureFinalName}, Pos: {Pos}, Size: {Size}");
                }
            }
        }
        public void SPRITE_CreateSpriteBatch(string SpriteName, string SpriteCategory, string TextureName, string TextureCategory, List<SPRITE_COOR_DATA> CoorDataList)
        {
            int Iteration = 0;
            foreach (SPRITE_COOR_DATA ThisCoordata in CoorDataList)
            {
                SPRITE_CreateSprite(SpriteName + "_" + Iteration, SpriteCategory, TextureName, TextureCategory, ThisCoordata);
                Iteration++;
            }
        }
        public void SPRITE_PrintAllSpriteSheet(string Category)
        {
            string FinalCategory = Category + EntityTextureCategory + this.Name + Convert.ToString(EntityOrder);
            SPRITE_SHEET_MANAGER.PrintAllSpriteSheet(FinalCategory);
        }
        public void SPRITE_CreateSpriteAnimation(string AnimationName, string TextureName, string SpriteCategory, string TextureCategory, List<SPRITE_COOR_DATA> CoorData)
        {
            string FinalTextureCategory = TextureCategory + EntityTextureCategory + this.Name + Convert.ToString(EntityOrder);
            string FinalSpriteCategory = SpriteCategory + EntityTextureCategory + this.Name + Convert.ToString(EntityOrder);
            int Iteration = 0;
            Vector2 CenterPoint = Vector2.Zero;
            foreach (SPRITE_COOR_DATA ThisCoordata in CoorData)
            {
                CenterPoint = ThisCoordata.Size / 2;
                SPRITE_CreateSprite(AnimationName + TextureName + Convert.ToString(Iteration), SpriteCategory, TextureName, FinalTextureCategory, ThisCoordata);
                Iteration++;
            }
            SPRITE_SHEET_MANAGER.CreateSpriteAnimation(AnimationName, FinalSpriteCategory, SPRITE_SHEET_MANAGER.AddSpriteSheetSequence(AnimationName + TextureName, 0, Iteration - 1), CenterPoint);
        }
        public void SPRITE_CreateSpriteAnimation(string AnimationName, string AnimationCategory, string TextureName, string TextureCategory, int Width, int Height, int Rows, int Columns)
        {
            string FinalTextureCategory = TextureCategory + EntityTextureCategory + this.Name + Convert.ToString(EntityOrder);
            string FinalAnimationName = AnimationName + this.Name + Convert.ToString(EntityOrder);
            string FinalAnimationCategory = AnimationCategory + EntitySpriteAnimationCategory + this.Name + Convert.ToString(EntityOrder);
            for (int i = 0; i < Columns; i++)
            {
                for (int j = 0; j < Rows; j++)
                {
                    SPRITE_SHEET_MANAGER.CreateSpriteSheet(FinalAnimationName + Convert.ToString(j + i), FinalAnimationCategory, TextureName, FinalTextureCategory, new Vector2(j * Width, i * Height), new Vector2(Width, Height));
                }
            }
            SPRITE_SHEET_MANAGER.CreateSpriteAnimation(FinalAnimationName, FinalAnimationCategory, SPRITE_SHEET_MANAGER.AddSpriteSheetSequence(FinalAnimationName, 0, (Rows * Columns) - 1), new Vector2(Width / 2, Height / 2));
        }
        public void SPRITE_RenderSprite(string SpriteName, string Category, FABRICK_TRANSFORM SpriteTransform, float Transparency = 0f, bool isUi = false, SDL.FlipMode Flip = SDL.FlipMode.None, float Parallax = 1)
        {
            FABRICK_TRANSFORM ThisTransform = new(SpriteTransform.GetPosition(), SpriteTransform.GetSize(), SpriteTransform.GetAngle(), SpriteTransform.GetCenterPoint());

            string FinalCategory = Category + EntityTextureCategory + this.Name + Convert.ToString(EntityOrder);
            SPRITE_SHEET_MANAGER.RenderSprite(SpriteName, FinalCategory, ThisTransform, Transparency, isUi, Flip, Parallax);
        }
        public void SPRITE_RenderSpriteAnimation(string AnimationName, string Category, FABRICK_TRANSFORM CurrentTranform, float Transparency = 0, bool isUi = false, SDL.FlipMode Flip = SDL.FlipMode.None, float Parallax = 1, int FPS = 24, bool Loop = true)
        {
            FABRICK_TRANSFORM ThisTransform = new(CurrentTranform.GetPosition(), CurrentTranform.GetSize(), CurrentTranform.GetAngle(), CurrentTranform.GetCenterPoint());
            string FinalAimationName = AnimationName + this.Name + Convert.ToString(EntityOrder);
            string FinalAnimationCategory = Category + EntitySpriteAnimationCategory + this.Name + Convert.ToString(EntityOrder);
            string KeyWorker = AnimationName + this.Name + Convert.ToString(EntityOrder);
            SPRITE_SHEET_MANAGER.RenderSpriteAnimation(SPRITE_SHEET_MANAGER.AutoPlaySpriteAnimation(
                FinalAimationName,
                FinalAnimationCategory,
                KeyWorker,
                Loop,
                FPS
            ), ThisTransform, Transparency, isUi, Flip, Parallax);
        }
        public void SPRITE_CreateSpriteLayer(string SpriteLayerName, string LayerCategory, Dictionary<string, string> SpriteNameAndCategory, nint Renderer)
        {
            string FinalCategory = LayerCategory + EntitySpriteLayerCategory + this.Name + Convert.ToString(EntityOrder);
            if (SpriteLayer.ContainsKey(SpriteLayerName))
            {
                if(SpriteLayer[SpriteLayerName] == FinalCategory)
                {
                    return;
                }
            }
            /*
            1. Create Address Dictionary
            2. Check That Address Existence From SPRITE_SHEET_MANAGER.SpriteSheetList
            3. Create Texture Passes
            4. Add That Texture to SpriteLayer:List<string> and TEXTURE_MANAGER
            */
            FABRICK_DEBUG.Log($"[FABRICK_ENTITY : {this.Name}] Creating SpriteLayer: {SpriteLayerName}, Category: {LayerCategory} !!");
            
            nint TexturePasses = nint.Zero;
            Vector2 MaxSize = Vector2.Zero;
            
            //Dictionary<string, SPRITE_COOR_DATA> Sprites = new();

            // foreach (string ThisKey in SpriteNameAndCategory.Keys)
            // {
            //     string _FinalCategory = SpriteNameAndCategory[ThisKey] + EntityTextureCategory + this.Name;
            //     SPRITE_SHEET ThisSprite = SPRITE_SHEET_MANAGER.GetSpriteSheetNameBySheetName(ThisKey, _FinalCategory);

            //     MaxSize = new Vector2(Math.Max(MaxSize.X, ThisSprite.SRC.W), Math.Max(MaxSize.Y, ThisSprite.SRC.H));

            //     if(ThisSprite.TextureName == "")
            //     {
            //         FABRICK_DEBUG.SimpleMessageWarning($"[FABRICK_ENTITY : {this.Name}] Sprite not found: {ThisKey}, category: {_FinalCategory}");
            //         continue;
            //     }
            //     Textures.Add(ThisSprite.TextureName, new(new Vector2(ThisSprite.SRC.X, ThisSprite.SRC.Y), new Vector2(ThisSprite.SRC.W, ThisSprite.SRC.H)));
            // }
            // Checking max size of all sprite in the layer
            foreach (string ThisKey in SpriteNameAndCategory.Keys)
            {
                string _FinalCategory = SpriteNameAndCategory[ThisKey] + EntityTextureCategory + this.Name + Convert.ToString(EntityOrder);
                SPRITE_SHEET ThisSprite = SPRITE_SHEET_MANAGER.GetSpriteSheetNameBySheetName(ThisKey, _FinalCategory);

                if (ThisSprite.TextureName == "")
                {
                    FABRICK_DEBUG.SimpleMessageWarning($"[FABRICK_ENTITY : {this.Name}] Sprite not found: {ThisKey}, category: {_FinalCategory}");
                    continue;
                }
                MaxSize = new Vector2(Math.Max(MaxSize.X, ThisSprite.SRC.W), Math.Max(MaxSize.Y, ThisSprite.SRC.H));
            }

            TexturePasses = SDL.CreateTexture(Renderer, SDL.PixelFormat.ARGB8888, SDL.TextureAccess.Target, (int)MaxSize.X, (int)MaxSize.Y);
            SDL.SetRenderTarget(Renderer, TexturePasses);
            foreach (string ThisTexture in SpriteNameAndCategory.Keys)
            {
                string _FinalCategory = SpriteNameAndCategory[ThisTexture] + EntityTextureCategory + this.Name + Convert.ToString(EntityOrder);
                FABRICK_DEBUG.Log($"[FABRICK_ENTITY : {this.Name}] Rendering: {ThisTexture}, Category: {_FinalCategory}");
                SPRITE_SHEET_MANAGER.RenderSprite(ThisTexture, _FinalCategory, new FABRICK_TRANSFORM(Vector2.Zero, MaxSize, 0), 0, true, SDL.FlipMode.None, 1);
            }
            
            FABRICK_TEXTURE_MANAGER.AssignTextureNoFile(SpriteLayerName, FinalCategory, TexturePasses);
            SpriteLayer.Add(SpriteLayerName, FinalCategory);
            SDL.SetRenderTarget(Renderer, 0);
            
            FABRICK_DEBUG.Log($"[FABRICK_ENTITY : {this.Name}] Created SpriteLayer: {SpriteLayerName}, Category: {FinalCategory} !!");
        }
        public void SPRITE_RenderSpriteLayer(string SpriteLayerName, string LayerCategory, FABRICK_TRANSFORM Tranform, float Transparency = 0, bool isUi = false, SDL.FlipMode Flip = SDL.FlipMode.None, float Parallax = 1)
        {
            FABRICK_TRANSFORM ThisTransform = new(Tranform.GetPosition(), Tranform.GetSize(), Tranform.GetAngle(), Transform.GetCenterPoint());
            string FinalCategory = LayerCategory + EntitySpriteLayerCategory + this.Name + Convert.ToString(EntityOrder);
            string FinalTextureName = SpriteLayerName + "@" + FinalCategory + Convert.ToString(EntityOrder);
            
            if(FABRICK_TEXTURE_MANAGER.TextureDataList.ContainsKey(FinalTextureName))
            {
                FABRICK_DRAW_TEXTURE.RenderTexture(FinalTextureName, ThisTransform.GetPosition(), ThisTransform.GetSize(), ThisTransform.GetAngle(), Transparency, isUi, Parallax, Flip);
            }
        }
        public void SPRITE_RenderSpriteLayer(string SpriteLayerName, string LayerCategory, Vector2 Pos, float Angle = 0, float Size = 1, float Transparency = 0, bool isUi = false, SDL.FlipMode Flip = SDL.FlipMode.None, float Parallax = 1)
        {
            string FinalCategory = LayerCategory + EntitySpriteLayerCategory + this.Name + Convert.ToString(EntityOrder);
            string FinalTextureName = SpriteLayerName + "@" + FinalCategory + Convert.ToString(EntityOrder);

            if(FABRICK_TEXTURE_MANAGER.TextureDataList.ContainsKey(FinalTextureName))
            {
                FABRICK_DRAW_TEXTURE.RenderTexture(FinalTextureName, Pos, Angle, Size, Transparency, isUi, Parallax, Flip);
            }
        }
        public void SPRITE_DestroyAllTexture()
        {
            if(!UnloadSpriteTextureWhenEntityRemoved) return;
            FABRICK_DEBUG.Log($"[FABRICK_ENTITY: {this.Name}] Unloading All Assigned Texture Sprite Sheet");
            FABRICK_TEXTURE_MANAGER.UnloadTextureByList(SpriteTextureList);
        }
    }
}