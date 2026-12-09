using System.Numerics;
using Fabrick.ENGINE.DEBUG;
using Fabrick.ENGINE.EDITOR.ITEMS;
using Fabrick.ENGINE.ENTITY;
using Fabrick.ENGINE.INPUT;
using Fabrick.ENGINE.MATH;
using Fabrick.ENGINE.RENDERER;
using Fabrick.ENGINE.SCENE_MANAGER;
using Fabrick.ENGINE.VISUAL_NOVEL;

namespace Fabrick.ENGINE.EDITOR
{
    public class FABRICK_DEV_ENTITY_EDITOR
    {
        public LIST_WINDOW LIST_WINDOW = new LIST_WINDOW();
        private MANIPULATOR MANIPULATOR = new();
        private static List<MENU_ITEM_ENTITY> ObjectList = new List<MENU_ITEM_ENTITY>();
        public bool IsRun = true;

        public void Initialize()
        {
            LIST_WINDOW.Initialize("Scene Entity List", new Vector2(20, 20));
            MANIPULATOR.Initialize();
        }
        public void Update()
        {
            if (IsRun)
            {
                Hotkeys();
                MANIPULATOR.Update();
                EngineEditorHandler();
                UpdateLatestItem();

                MANIPULATOR.Render();

                LIST_WINDOW.Update(ObjectList);
                EDITOR_MANAGER.SetFocusWindow(LIST_WINDOW.OnFocusClick());
            }
            else
            {
                foreach (MENU_ITEM_ENTITY ThisKey in ObjectList)
                {
                    ObjectList[ObjectList.IndexOf(ThisKey)].IsFocused = false;
                }
            }
        }
        private void Hotkeys()
        {
            if ((FABRICK_INPUT.IsKeyDown(SDL3.SDL.Scancode.LCtrl) || FABRICK_INPUT.IsKeyDown(SDL3.SDL.Scancode.RCtrl)) && FABRICK_INPUT.IsKeyPressed(SDL3.SDL.Scancode.S))
            {
                bool SavingAction = false;
                FABRICK_DEBUG.Log("[FABRICK_DEV_ENTITY_EDITOR] Saving Action");
                SavingAction = FABRICK_DEBUG.DialogueBoolInput("FABRICK_DEV_ENTITY_EDITOR", "Do You Want To Save?");
                if (SavingAction)
                {
                    _ = FABRICK_ENTITY_RWDATA.WriteEntityData(FABRICK_SCENE_MANAGER.GetCurrentScene());
                }
            }
            if (FABRICK_INPUT.IsKeyDown(SDL3.SDL.Scancode.U))
            {
                LIST_WINDOW.SetPos(new Vector2(600, 700));
            }

            // Camera Focus
            if (FABRICK_INPUT.IsKeyPressed(SDL3.SDL.Scancode.F))
            {
                // Getting Position of Focused Entity
                Vector2 ThisEntityPos = Vector2.Zero;
                
                foreach(MENU_ITEM_ENTITY ThisObject in ObjectList){
                    if (ThisObject.IsFocused == true)
                    {
                        foreach (FABRICK_ENTITY ThisEntity in FABRICK_ENTITY_MANAGER.ENTITY_LIST)
                        {
                            if (ThisObject.Name == ThisEntity.Name && ThisObject.Id == ThisEntity.Id && ThisObject.Category == ThisEntity.Category && ThisObject.Unremovable == ThisEntity.Unremovable && ThisObject.EntityOrder == ThisEntity.EntityOrder)
                            {
                                ThisEntityPos = ThisEntity.Transform.GetPosition();
                            }
                        }
                        foreach (FABRICK_ENTITY ThisEntity in FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST)
                        {
                            if (ThisObject.Name == ThisEntity.Name && ThisObject.Id == ThisEntity.Id && ThisObject.Category == ThisEntity.Category && ThisObject.Unremovable == ThisEntity.Unremovable && ThisObject.EntityOrder == ThisEntity.EntityOrder)
                            {
                               ThisEntityPos = ThisEntity.Transform.GetPosition();
                            }
                        }
                    }
                }

                FABRICK_CAMERA_MANAGER.CurrentCameraList[FABRICK_CAMERA_MANAGER.GetCurrentCamera()].SetCameraPos(ThisEntityPos);
            }

            if (FABRICK_INPUT.IsKeyPressed(SDL3.SDL.Scancode.Delete))
            {
                // Scan Focushed
                bool Action = false;
                string _name = "";
                int _id = 0;
                string _category = "";
                bool _unremovable = false;
                int _entityOrder = 0;

                foreach (MENU_ITEM_ENTITY ThisItem in ObjectList)
                {
                    if (ThisItem.IsFocused)
                    {
                        Action = true;
                        _name = ThisItem.Name;
                        _id = ThisItem.Id;
                        _category = ThisItem.Category;
                        _unremovable = ThisItem.Unremovable;
                        _entityOrder = ThisItem.EntityOrder;
                    }
                }

                if (!Action)
                {
                    return;
                }

                FABRICK_ENTITY_MANAGER.RemoveAssignedEntity(_name, _id, _category, _entityOrder, _unremovable);

                for (int i = 0; i < ObjectList.Count; i++)
                {
                    ObjectList[i].IsFocused = false;
                }
            }
        }
        public static void AddObjectList(FABRICK_ENTITY Entity, string ExtraName = "")
        {
            bool Cancel = false;
            MENU_ITEM_ENTITY Item = new MENU_ITEM_ENTITY(Entity.Name + ExtraName, Entity.Id, Entity.Category, Entity.Unremovable, Entity.EntityOrder, ()=>ActionOnClick(Entity.Name + ExtraName, Entity.Id, Entity.Category, Entity.Unremovable, Entity.EntityOrder));

            // for (int i = 0; i < ObjectList.Count; i++)
            // {
            //     if (ObjectList[i].Name == Item.Name && ObjectList[i].Id == Item.Id && ObjectList[i].Category == Item.Category && Item.Unremovable == ObjectList[i].Unremovable && Item.EntityOrder == ObjectList[i].EntityOrder)
            //     {
            //         Cancel = false;
            //     }
            // }
            if (Cancel)
            {
                return;
            }
            ObjectList.Add(Item);
        }
        public static void ActionOnClick(string Name, int Id, string Category, bool Unremovable, int EntityOrder)
        {
            for (int i = 0; i < ObjectList.Count; i++){
                ObjectList[i].IsFocused = false;
                if (ObjectList[i].Name == Name && ObjectList[i].Id == Id && ObjectList[i].Category == Category && ObjectList[i].Unremovable == Unremovable && ObjectList[i].EntityOrder == EntityOrder)
                {
                    ObjectList[i].IsFocused = true;
                }
            }
        }
        private void EngineEditorHandler()
        {
            foreach(MENU_ITEM_ENTITY ThisObject in ObjectList){
                if (ThisObject.IsFocused == true)
                {
                    foreach (FABRICK_ENTITY ThisEntity in FABRICK_ENTITY_MANAGER.ENTITY_LIST)
                    {
                        if (ThisObject.Name == ThisEntity.Name && ThisObject.Id == ThisEntity.Id && ThisObject.Category == ThisEntity.Category && ThisObject.Unremovable == ThisEntity.Unremovable && ThisObject.EntityOrder == ThisEntity.EntityOrder)
                        {
                            FABRICK_DRAW_SHAPE.DrawRect(ThisEntity.Transform.GetPosition() - new Vector2(15, 15), new Vector2(30, 30), new FABRICK_COLOR(255, 0, 255, 255));
                            MANIPULATOR.SetPosition(ThisEntity.Transform.GetPosition());
                            MANIPULATOR.SetActiveState(true);
                            FABRICK_ENTITY_MANAGER.ENTITY_LIST[FABRICK_ENTITY_MANAGER.ENTITY_LIST.IndexOf(ThisEntity)].Transform = MANIPULATOR.UpdateEntity(ThisEntity.Transform);
                            FABRICK_DEBUG.Log($"[FABRICK_DEV_ENTITY_EDITOR] Updating Entity: {ThisEntity.Name}, ID: {ThisEntity.Id}, Category: {ThisEntity.Category}, Position: {ThisEntity.Transform.GetPosition()}");
                        }
                    }
                    foreach (FABRICK_ENTITY ThisEntity in FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST)
                    {
                        if (ThisObject.Name == ThisEntity.Name && ThisObject.Id == ThisEntity.Id && ThisObject.Category == ThisEntity.Category && ThisObject.Unremovable == ThisEntity.Unremovable && ThisObject.EntityOrder == ThisEntity.EntityOrder)
                        {
                            FABRICK_DRAW_SHAPE.DrawRect(ThisEntity.Transform.GetPosition() - new Vector2(15, 15), new Vector2(30, 30), new FABRICK_COLOR(255, 0, 255, 255));
                            MANIPULATOR.SetPosition(ThisEntity.Transform.GetPosition());
                            MANIPULATOR.SetActiveState(true);
                            FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST[FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST.IndexOf(ThisEntity)].Transform = MANIPULATOR.UpdateEntity(ThisEntity.Transform);
                        }
                    }
                    if (FABRICK_SCENE_MANAGER.IsAllNonOverlaySceneStopped)
                    {
                        FABRICK_ENTITY? ThisEntity;
                        foreach (string ThisKeyEntity in FABRICK_SCENARIO_MANAGER.PortraitsCastList.Keys)
                        {
                            ThisEntity = FABRICK_SCENARIO_MANAGER.PortraitsCastList[ThisKeyEntity];

                            if (ThisObject.Name == ThisEntity.Name + "@" + ThisKeyEntity && ThisObject.Id == ThisEntity.Id && ThisObject.Category == ThisEntity.Category && ThisObject.Unremovable == ThisEntity.Unremovable && ThisObject.EntityOrder == ThisEntity.EntityOrder)
                            {
                                FABRICK_DRAW_SHAPE.DrawRect(ThisEntity.Transform.GetPosition() - new Vector2(15, 15), new Vector2(30, 30), new FABRICK_COLOR(255, 0, 255, 255));
                                MANIPULATOR.SetPosition(ThisEntity.Transform.GetPosition());
                                MANIPULATOR.SetActiveState(true);
                                FABRICK_SCENARIO_MANAGER.PortraitsCastList[ThisKeyEntity].Transform = MANIPULATOR.UpdateEntity(ThisEntity.Transform);
                            }
                        }

                        ThisEntity = FABRICK_SCENARIO_MANAGER.ThisDialogueText;
                        if (ThisEntity != null && ThisObject.Name == ThisEntity.Name && ThisObject.Id == ThisEntity.Id && ThisObject.Category == ThisEntity.Category && ThisObject.Unremovable == ThisEntity.Unremovable && ThisObject.EntityOrder == ThisEntity.EntityOrder)
                        {
                            FABRICK_DRAW_SHAPE.DrawRect(ThisEntity.Transform.GetPosition() - new Vector2(15, 15), new Vector2(30, 30), new FABRICK_COLOR(255, 0, 255, 255));
                            MANIPULATOR.SetPosition(ThisEntity.Transform.GetPosition());
                            MANIPULATOR.SetActiveState(true);
                            FABRICK_SCENARIO_MANAGER.ThisDialogueText.Transform = MANIPULATOR.UpdateEntity(ThisEntity.Transform);
                        }
                        ThisEntity = FABRICK_SCENARIO_MANAGER.CoiceEntity;
                        if (ThisEntity != null && ThisObject.Name == ThisEntity.Name && ThisObject.Id == ThisEntity.Id && ThisObject.Category == ThisEntity.Category && ThisObject.Unremovable == ThisEntity.Unremovable && ThisObject.EntityOrder == ThisEntity.EntityOrder)
                        {
                            FABRICK_DRAW_SHAPE.DrawRect(ThisEntity.Transform.GetPosition() - new Vector2(15, 15), new Vector2(30, 30), new FABRICK_COLOR(255, 0, 255, 255));
                            MANIPULATOR.SetPosition(ThisEntity.Transform.GetPosition());
                            MANIPULATOR.SetActiveState(true);
                            FABRICK_SCENARIO_MANAGER.CoiceEntity.Transform = MANIPULATOR.UpdateEntity(ThisEntity.Transform);
                        }
                    }
                }
            }
        }
        private void UpdateLatestItem()
        {
            InitialGetItem();
            List<bool> IsFocushedSave = new List<bool>();
            
            int PrevCount = 0;
            if (!FABRICK_SCENE_MANAGER.IsAllNonOverlaySceneStopped)
            {
                for (int i = 0; i < FABRICK_ENTITY_MANAGER.ENTITY_LIST.Count; i++)
                {
                    IsFocushedSave.Add(ObjectList[i].IsFocused);
                    PrevCount++;
                }
                for (int i = 0; i < FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST.Count; i++)
                {
                    IsFocushedSave.Add(ObjectList[PrevCount + i].IsFocused);
                    PrevCount++;
                }
            }
            if (FABRICK_SCENE_MANAGER.IsAllNonOverlaySceneStopped)
            {
                int i = 0;
                foreach (string ThisKey in FABRICK_SCENARIO_MANAGER.PortraitsCastList.Keys)
                {
                    IsFocushedSave.Add(ObjectList[i].IsFocused);
                    PrevCount++;
                    i++;
                }
                if (FABRICK_SCENARIO_MANAGER.ThisDialogueText != null)
                {
                    IsFocushedSave.Add(ObjectList[PrevCount].IsFocused);
                    PrevCount++;
                }
                if (FABRICK_SCENARIO_MANAGER.CoiceEntity != null)
                {
                    IsFocushedSave.Add(ObjectList[PrevCount].IsFocused);
                }
            }
            

            ObjectList.Clear();
            PrevCount = 0;

            if (!FABRICK_SCENE_MANAGER.IsAllNonOverlaySceneStopped)
            {
                for (int i = 0; i < FABRICK_ENTITY_MANAGER.ENTITY_LIST.Count; i++)
                {
                    AddObjectList(FABRICK_ENTITY_MANAGER.ENTITY_LIST[i]);
                    ObjectList[i].IsFocused = IsFocushedSave[i];
                    PrevCount++;
                }
                for (int i = 0; i < FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST.Count; i++)
                {
                    AddObjectList(FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST[i]);
                    ObjectList[PrevCount + i].IsFocused = IsFocushedSave[PrevCount + i];
                    PrevCount++;
                }
            }

            if (FABRICK_SCENE_MANAGER.IsAllNonOverlaySceneStopped)
            {
                int i = 0;
                foreach (string ThisKey in FABRICK_SCENARIO_MANAGER.PortraitsCastList.Keys)
                {
                    AddObjectList(FABRICK_SCENARIO_MANAGER.PortraitsCastList[ThisKey], "@" + ThisKey);
                    ObjectList[PrevCount + i].IsFocused = IsFocushedSave[PrevCount + i];
                    i++;
                }
                PrevCount = i;
                if (FABRICK_SCENARIO_MANAGER.ThisDialogueText != null)
                {
                    AddObjectList(FABRICK_SCENARIO_MANAGER.ThisDialogueText);
                    ObjectList[PrevCount].IsFocused = IsFocushedSave[PrevCount];
                    PrevCount++;
                }
                if (FABRICK_SCENARIO_MANAGER.CoiceEntity != null)
                {
                    AddObjectList(FABRICK_SCENARIO_MANAGER.CoiceEntity);
                    ObjectList[PrevCount].IsFocused = IsFocushedSave[PrevCount];
                }
            }
        }
        private void InitialGetItem()
        {
            if (!FABRICK_SCENE_MANAGER.IsAllNonOverlaySceneStopped)
            {
                for (int i = 0; i < FABRICK_ENTITY_MANAGER.ENTITY_LIST.Count; i++)
                {
                    AddObjectList(FABRICK_ENTITY_MANAGER.ENTITY_LIST[i]);
                }
                for (int i = 0; i < FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST.Count; i++)
                {
                    AddObjectList(FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST[i]);
                }
            }
            else
            {
                foreach (string ThisKey in FABRICK_SCENARIO_MANAGER.PortraitsCastList.Keys)
                {
                    AddObjectList(FABRICK_SCENARIO_MANAGER.PortraitsCastList[ThisKey], "@" + ThisKey);
                }
                
                if(FABRICK_SCENARIO_MANAGER.ThisDialogueText != null) AddObjectList(FABRICK_SCENARIO_MANAGER.ThisDialogueText);
                if(FABRICK_SCENARIO_MANAGER.CoiceEntity != null) AddObjectList(FABRICK_SCENARIO_MANAGER.CoiceEntity);
            }
        }
    }
}