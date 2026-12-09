using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Fabrick.ENGINE.DEBUG;

namespace Fabrick.ENGINE.ENTITY
{
    public struct ENTITY_RWDATA_TRANSFORM_DATA
    {
        public float PosX {get; set;} 
        public float PosY {get; set;}
        public float SizeX {get; set;}
        public float SizeY {get; set;}
        public float Angle {get; set;}
    }
    public class FABRICK_ENTITY_RWDATA_STRUCT
    {
        public string? Name {get; set; }
        public string? Category {get; set;}
        public int Id {get; set;}

        public int EntityOrder {get; set;}

        public bool Unremovable {get; set;}
        public float PosX {get; set;} = 0f;
        public float PosY {get; set;} = 0f;
        public float SizeX {get; set;} = 1f;
        public float SizeY {get; set;} = 1f;
        public float Angle {get; set;} = 0f;
    }
    public class FABRICK_ENTITY_RWDATA
    {
        public static string AssetsPath = "";
        private static string FolderName = "Scene";
        private static string FileExtension = ".json";
        public static void SetAssetsPath(string Path)
        {
            AssetsPath = Path + "\\";
        }
        public static async Task WriteEntityData(string Name)
        {
            FABRICK_DEBUG.Log($"[ENTITY_MANAGER] Write Entity Data for {Name} ...");
            string PT = "";
            
            PT = Path.Combine(AssetsPath, FolderName);
            if (!Directory.Exists(PT))
            {
                FABRICK_DEBUG.Log($"[ENTITY_MANAGER] Creating new directory cuz ts didnt exist: {PT}...");
                Directory.CreateDirectory(PT);
            }
            PT = Path.Combine(PT, Name + FileExtension);
            var resolver = new DefaultJsonTypeInfoResolver();

            resolver.Modifiers.Add(typeInfo =>
            {
                foreach (var property in typeInfo.Properties)
                {
                    property.ShouldSerialize = (obj, value) =>
                    {
                        if (value == null)
                            return false;

                        if (value is string str)
                            return !string.IsNullOrWhiteSpace(str);

                        if (value is string str1)
                            return str1 != "0";

                        if (value is int i)
                            return i != 0;

                        if (value is float f)
                            return f != 0;

                        if (value is double d)
                            return d != 0;
                        
                        if (value is bool b)
                            return b != false;

                        return true;
                    };
                }
            });
            var options = new JsonSerializerOptions
            {
                //TypeInfoResolver = resolver,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                WriteIndented = true
            };

            FABRICK_DEBUG.Log($"[ENTITY_MANAGER] Writing...");
            
            List<FABRICK_ENTITY> L = new();
            for (int i = 0; i < FABRICK_ENTITY_MANAGER.ENTITY_LIST.Count; i++)
            {
                L.Add(FABRICK_ENTITY_MANAGER.ENTITY_LIST[i]);
            }
            for (int i = 0; i < FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST.Count; i++)
            {
                L.Add(FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST[i]);
            }

            string EntityDataString = JsonSerializer.Serialize(L, options);
            
            File.WriteAllText(PT, EntityDataString);

            FABRICK_DEBUG.Log($"[ENTITY_MANAGER] Write Entity Data for {Name} finished!!");
        }
        public static bool ReadEntityData(string Name)
        {
            FABRICK_DEBUG.Log($"[FABRICK_ENTITY_RWDATA] Reading Entity Data for {Name} ...");
            string PT = "";
            PT = Path.Combine(AssetsPath, FolderName);
            if (!Directory.Exists(PT))
            {
                FABRICK_DEBUG.SimpleMessageError($"[FABRICK_ENTITY_RWDATA] Directory: {PT} not found!!");
                return false;
            }
            PT = Path.Combine(PT, Name + FileExtension);
            if (!File.Exists(PT))
            {
                FABRICK_DEBUG.SimpleMessageError($"[FABRICK_ENTITY_RWDATA] File: {PT} not found");
                return false;
            }

            FABRICK_ENTITY_MANAGER.RemoveAllEntityList();
            
            string EntityDataString = File.ReadAllText(PT);
            List<FABRICK_ENTITY> I = JsonSerializer.Deserialize<List<FABRICK_ENTITY>>(EntityDataString) ?? new();


            for (int i = 0; i < I.Count; i++)
            {
                if (I[i].Unremovable)
                {
                    FABRICK_ENTITY_MANAGER.AssignEntityList(I[i].Name, I[i].Id, I[i].Category, i, true);
                    FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST[^1].Transform = I[i].Transform;
                    FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST[^1].Visibility = I[i].Visibility;
                    FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST[^1].EntityOrder = I[i].EntityOrder;

                }
                else
                {
                    FABRICK_ENTITY_MANAGER.AssignEntityList(I[i].Name, I[i].Id, I[i].Category, i, false);
                    FABRICK_ENTITY_MANAGER.ENTITY_LIST[^1].Transform = I[i].Transform;
                    FABRICK_ENTITY_MANAGER.ENTITY_LIST[^1].Visibility = I[i].Visibility;
                    FABRICK_ENTITY_MANAGER.ENTITY_LIST[^1].EntityOrder = I[i].EntityOrder;
                }
            }
            FABRICK_ENTITY_MANAGER.EntityOrder = I.Count;
            
            // for (int i = 0; i < I.Count; i++)
            // {
            //     FABRICK_DEBUG.Log($"[FABRICK_ENTITY_RWDATA] Read Entity Data, Name: {I[i].Name}");
            //     if (I[i].Unremovable) //Bagaimana ngecek kalau sudah ada di memory biar enggak Assign lagi?
            //     {
            //         bool Adding = true;
            //         foreach (FABRICK_ENTITY ThisEntity in FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST)
            //         {
            //             FABRICK_ENTITY_MANAGER.UnremovableEntityOrder = Math.Max(FABRICK_ENTITY_MANAGER.UnremovableEntityOrder, I[i].EntityOrder + 1);

            //             if(ThisEntity.EntityOrder == I[i].EntityOrder && 
            //                 ThisEntity.Name == I[i].Name &&
            //                 ThisEntity.Id == I[i].Id &&
            //                 ThisEntity.Category == I[i].Category)
            //             {
            //                 //This Entity Order Already in Unremovable!! Then shouldnt be add again
            //                 FABRICK_DEBUG.Log($"[FABRICK_ENTITY_RWDATA] This Entity Order already on the Unremovable List!! : {ThisEntity.EntityOrder}, {ThisEntity.Name}, {ThisEntity.Id}");
            //                 Adding = false;
            //             }
            //         }
            //         if (Adding)
            //         {
            //             int U = I[i].EntityOrder;

            //             FABRICK_ENTITY_MANAGER.AssignEntityList(I[i].Name, I[i].Id, I[i].Category, I[i].EntityOrder, true);
            //             FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST[U].Transform.SetPosition(new System.Numerics.Vector2(I[i].PosX, I[i].PosY));
            //             FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST[U].Transform.SetSize(new System.Numerics.Vector2(I[i].SizeX, I[i].SizeY));
            //             FABRICK_ENTITY_MANAGER.UNREMOVABLE_ENTITY_LIST[U].Transform.SetAngle(I[i].Angle);
            //         }
            //     }
            //     else
            //     {
            //         foreach (FABRICK_ENTITY ThisEntity in FABRICK_ENTITY_MANAGER.ENTITY_LIST)
            //         {
            //             FABRICK_ENTITY_MANAGER.EntityOrder = Math.Max(FABRICK_ENTITY_MANAGER.EntityOrder, I[i].EntityOrder + 1);
        
            //             if(ThisEntity.EntityOrder == I[i].EntityOrder &&
            //                 ThisEntity.Name == I[i].Name &&
            //                 ThisEntity.Id == I[i].Id &&
            //                 ThisEntity.Category == I[i].Category)
            //             {
            //                 //This Entity Order Already in Normal List!! Then shouldnt be add again
            //                 FABRICK_DEBUG.Log($"[ENTITY MANAGER] This Entity Order already on the Normal List!! : {ThisEntity.EntityOrder}");
            //                 continue;
            //             }
            //         }
            //         if(I[i].Name is not null && I[i].Category is not null)
            //         {
            //             FABRICK_DEBUG.Log($"[ENTITY_MANAGER] Assigning Entity to Normal List, Name: {I[i].Name}, Id: {I[i].Id}, Category: {I[i].Category}, Entity Order: {I[i].EntityOrder}");
            //         }
            //         else
            //         {
            //             FABRICK_DEBUG.SimpleMessageError($"[ENTITY_MANAGER] Entity Name or Category is null!!");
            //             return false;
            //         }
            //         int U = I[i].EntityOrder;
            //         FABRICK_ENTITY_MANAGER.AssignEntityList(I[i].Name, I[i].Id, I[i].Category, I[i].EntityOrder, false);
            //         FABRICK_ENTITY_MANAGER.ENTITY_LIST[U].Transform.SetPosition(new System.Numerics.Vector2(I[i].PosX, I[i].PosY));
            //         FABRICK_ENTITY_MANAGER.ENTITY_LIST[U].Transform.SetSize(new System.Numerics.Vector2(I[i].SizeX, I[i].SizeY));
            //         FABRICK_ENTITY_MANAGER.ENTITY_LIST[U].Transform.SetAngle(I[i].Angle);
            //     }
            // }
            FABRICK_DEBUG.Log($"[ENTITY_MANAGER] Reading Entity Data for {Name} finished!!");
            return true;
        }

        private static FABRICK_ENTITY_RWDATA_STRUCT EntityToRWData(FABRICK_ENTITY Entity)
        {
            FABRICK_ENTITY_RWDATA_STRUCT t = new FABRICK_ENTITY_RWDATA_STRUCT();
            t.Name      = Entity.Name;
            t.Category  = Entity.Category;
            t.Id        = Entity.Id;

        // Transform Data 
            t.PosX = Entity.Transform.PositionX;
            t.PosY = Entity.Transform.PositionY;
            t.SizeX = Entity.Transform.SizeX;
            t.SizeY = Entity.Transform.SizeY;
            t.Angle = Entity.Transform.Angle;

            return t;
        }
    }
}