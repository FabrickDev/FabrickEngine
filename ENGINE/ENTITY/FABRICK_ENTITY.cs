using System.Numerics;
using Fabrick.ENGINE.CORE;
using Fabrick.ENGINE.DEBUG;
using Fabrick.ENGINE.PHYSICS;

namespace Fabrick.ENGINE.ENTITY
{
    public partial class FABRICK_ENTITY
    {
        public string Name                  {get; set; }= "";
        public string Category              {get; set; }= "";
        public int Id                       {get; set; } = 0;
        public int EntityOrder              {get; set; } = 0;
        public bool Unremovable             {get; set; } = false;

        public FABRICK_TRANSFORM Transform  {get; set; } = new FABRICK_TRANSFORM(0, 0, 1, 1, 0);
        public bool Visibility              {get; set; } = true;

        public float DeltaTime = 0f;
        public nint Renderer = 0;
        public Action? InitializeAction;
        public Action? UpdateAction;
        public Action? RenderAction;


        public virtual FABRICK_ENTITY Clone()
        {
            var Copy = (FABRICK_ENTITY)MemberwiseClone();
            // Copy.Name = Name;
            // Copy.Category = Category;
            // Copy.Id = Id;
            // Copy.EntityOrder = EntityOrder;
            // Copy.Unremovable = Unremovable;
            // Copy.Transform = Transform;
            // Copy.Visibility = Visibility;
            // Copy.InitializeAction = InitializeAction;
            // Copy.UpdateAction = UpdateAction;
            // Copy.RenderAction = RenderAction;
            // return new FABRICK_ENTITY { Name = this.Name,
            //                             Category = this.Category,
            //                             Id = this.Id,
            //                             Transform = this.Transform,
            //                             Visibility = this.Visibility,
            //                             InitializeAction = this.Initialize,
            //                             UpdateAction = this.Update,
            //                             RenderAction = this.Render };
            return Copy;
        }

        public void EntityInitialize(FABRICK_ENGINE Engine)
        {
            FABRICK_DEBUG.Log($"[FABRICK_ENTITY : {this.Name}] Initialize...");
            DeltaTime = Engine.DeltaTime;
            Renderer = Engine.GetRenderer();
            InitializeAction = Initialize;
            UpdateAction = Update;
            RenderAction = Render;
            InitializeAction?.Invoke();
            //FABRICK_DEBUG.Log($"[FABRICK_ENTITY : {this.Name}] Current Position: {Transform.GetPosition()}, Size: {Transform.GetSize()}, Angle: {Transform.GetAngle()}");
        }
        public void EntityUpdate(FABRICK_ENGINE Engine)
        {
            DeltaTime = Engine.DeltaTime;
            Renderer = Engine.GetRenderer();
            IsEngineDebugMode = Engine.IsEditorMode;
            UpdateAction?.Invoke();
        }
        public void EntityRender()
        {
            DEBUG_EDITOR_Update();
            if (RenderAction is null)
            {
                FABRICK_DEBUG.Log("RenderAction is null!!");
            }
            RenderAction?.Invoke();
            //Render();
            //FABRICK_DEBUG.Log($"[{this.Name} : {this.EntityOrder}] Rendering...");
        }
        public virtual void Initialize(){}
        public virtual void Update(){}
        public virtual void Render(){}
    }
}