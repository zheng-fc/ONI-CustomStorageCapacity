using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace CustomStorageCapacity
{
    public enum StorageCategory
    {
        Solid,
        Liquid,
        Gas
    }

    public enum StorageSubGroup
    {
        Core,
        Food,
        Conveyor,
        Bottler,
        RocketCargoBay
    }

    internal sealed class StorageTargetDefinition
    {
        public string PrefabId { get; }
        public StorageCategory Category { get; }
        public StorageSubGroup SubGroup { get; }

        public StorageTargetDefinition(string prefabId, StorageCategory category, StorageSubGroup subGroup)
        {
            PrefabId = prefabId;
            Category = category;
            SubGroup = subGroup;
        }
    }

    /// <summary>
    /// 统一管理所有固体、液体、气体存储容器的原始容量记录与倍率应用。
    /// </summary>
    public static class StorageCapacityManager
    {
        private static readonly StorageTargetDefinition[] TargetDefinitions =
        {
            // ====== 固体存储容器 ======
            new StorageTargetDefinition("StorageLocker", StorageCategory.Solid, StorageSubGroup.Core),          // 存储箱 (20,000 kg)
            new StorageTargetDefinition("StorageLockerSmart", StorageCategory.Solid, StorageSubGroup.Core),     // 智能存储箱 (20,000 kg)
            new StorageTargetDefinition("StorageTile", StorageCategory.Solid, StorageSubGroup.Core),            // 存储砖 (1,000 kg)
            new StorageTargetDefinition("ObjectDispenser", StorageCategory.Solid, StorageSubGroup.Core),        // 自动落物器 (20,000 kg)
            new StorageTargetDefinition("WoodStorage", StorageCategory.Solid, StorageSubGroup.Core),            // 木材存储箱 [DLC] (20,000 kg)

            new StorageTargetDefinition("RationBox", StorageCategory.Solid, StorageSubGroup.Food),              // 口粮箱 (150 kg)
            new StorageTargetDefinition("Refrigerator", StorageCategory.Solid, StorageSubGroup.Food),           // 冰箱 (100 kg)
            new StorageTargetDefinition("MiniFridge", StorageCategory.Solid, StorageSubGroup.Food),             // 迷你/壁挂冰箱 [DLC] (50 kg)

            new StorageTargetDefinition("SolidConduitInbox", StorageCategory.Solid, StorageSubGroup.Conveyor),  // 运输装载器 (1,000 kg)
            new StorageTargetDefinition("SolidConduitOutbox", StorageCategory.Solid, StorageSubGroup.Conveyor), // 运输存放器 (100 kg)

            new StorageTargetDefinition("CargoBay", StorageCategory.Solid, StorageSubGroup.RocketCargoBay),           // 固体货舱 (1,000 kg)
            new StorageTargetDefinition("CargoBayCluster", StorageCategory.Solid, StorageSubGroup.RocketCargoBay),    // 大型固体货舱 [眼冒金星] (27,000 kg)
            new StorageTargetDefinition("SolidCargoBaySmall", StorageCategory.Solid, StorageSubGroup.RocketCargoBay), // 小型固体货舱 [眼冒金星] (1,200 kg)

            // ====== 液体存储容器 ======
            new StorageTargetDefinition("LiquidReservoir", StorageCategory.Liquid, StorageSubGroup.Core),       // 储液库 (5,000 kg)
            new StorageTargetDefinition("MiniLiquidReservoir", StorageCategory.Liquid, StorageSubGroup.Core),   // 小型储液库 [联动Mod] (1,250 kg)
            new StorageTargetDefinition("LiquidBottler", StorageCategory.Liquid, StorageSubGroup.Bottler),      // 液体装瓶器 (200 kg)

            new StorageTargetDefinition("LiquidCargoBay", StorageCategory.Liquid, StorageSubGroup.RocketCargoBay),        // 液缸货舱 (1,000 kg)
            new StorageTargetDefinition("LiquidCargoBayCluster", StorageCategory.Liquid, StorageSubGroup.RocketCargoBay), // 大型液缸货舱 [眼冒金星] (27,000 kg)
            new StorageTargetDefinition("LiquidCargoBaySmall", StorageCategory.Liquid, StorageSubGroup.RocketCargoBay),   // 小型液缸货舱 [眼冒金星] (2,700 kg)

            // ====== 气体存储容器 ======
            new StorageTargetDefinition("GasReservoir", StorageCategory.Gas, StorageSubGroup.Core),             // 储气库 (1,000 kg)
            new StorageTargetDefinition("GasBottler", StorageCategory.Gas, StorageSubGroup.Bottler),            // 气体装罐器 (200 kg)

            new StorageTargetDefinition("GasCargoBay", StorageCategory.Gas, StorageSubGroup.RocketCargoBay),              // 气罐货舱 (1,000 kg)
            new StorageTargetDefinition("GasCargoBayCluster", StorageCategory.Gas, StorageSubGroup.RocketCargoBay),       // 大型气罐货舱 [眼冒金星] (11,000 kg)
            new StorageTargetDefinition("GasCargoBaySmall", StorageCategory.Gas, StorageSubGroup.RocketCargoBay)          // 小型气罐货舱 [眼冒金星] (360 kg)
        };

        private static readonly Dictionary<string, StorageTargetDefinition> DefinitionById =
            new Dictionary<string, StorageTargetDefinition>(StringComparer.Ordinal);

        private static readonly Dictionary<string, float> BaseCapacities =
            new Dictionary<string, float>(StringComparer.Ordinal);

        private static readonly Dictionary<string, float> BaseBottlerUserCapacities =
            new Dictionary<string, float>(StringComparer.Ordinal);

        private static readonly HashSet<StorageCapacitySync> ActiveInstances =
            new HashSet<StorageCapacitySync>();

        private static readonly FieldInfo BottlerUserMaxCapacityField =
            typeof(Bottler).GetField("userMaxCapacity", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        private static readonly FieldInfo CargoBayClusterUserMaxCapacityField =
            typeof(CargoBayCluster).GetField("userMaxCapacity", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        private static readonly FieldInfo StorageLockerFilteredStorageField =
            typeof(StorageLocker).GetField("filteredStorage", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        private static readonly FieldInfo RationBoxFilteredStorageField =
            typeof(RationBox).GetField("filteredStorage", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        private static readonly FieldInfo RefrigeratorFilteredStorageField =
            typeof(Refrigerator).GetField("filteredStorage", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        static StorageCapacityManager()
        {
            foreach (StorageTargetDefinition def in TargetDefinitions)
            {
                DefinitionById[def.PrefabId] = def;
            }
        }

        internal static void RegisterInstance(StorageCapacitySync instance)
        {
            if (instance != null)
            {
                ActiveInstances.Add(instance);
            }
        }

        internal static void UnregisterInstance(StorageCapacitySync instance)
        {
            if (instance != null)
            {
                ActiveInstances.Remove(instance);
            }
        }

        public static void ApplyAllMultipliers()
        {
            ApplyToAllPrefabs();

            foreach (StorageCapacitySync instance in ActiveInstances)
            {
                if (instance != null && instance.gameObject != null)
                {
                    ApplyToInstance(instance);
                }
            }
        }

        public static void ApplyToAllPrefabs()
        {
            if (Assets.BuildingDefs == null || Assets.BuildingDefs.Count == 0)
            {
                return;
            }

            foreach (StorageTargetDefinition target in TargetDefinitions)
            {
                BuildingDef buildingDef = Assets.GetBuildingDef(target.PrefabId);
                if (buildingDef == null || buildingDef.BuildingComplete == null)
                {
                    continue;
                }

                GameObject prefab = buildingDef.BuildingComplete;
                Storage storage = FindPrimaryStorage(prefab);
                if (storage == null)
                {
                    continue;
                }

                if (!BaseCapacities.TryGetValue(target.PrefabId, out float baseCapacity))
                {
                    baseCapacity = storage.capacityKg;
                    if (baseCapacity <= 0f)
                    {
                        continue;
                    }
                    BaseCapacities[target.PrefabId] = baseCapacity;

                    Bottler prefabBottler = prefab.GetComponent<Bottler>();
                    if (prefabBottler != null && BottlerUserMaxCapacityField != null)
                    {
                        float rawUserMax = (float)BottlerUserMaxCapacityField.GetValue(prefabBottler);
                        BaseBottlerUserCapacities[target.PrefabId] = rawUserMax;
                    }
                }

                StorageCapacitySync sync = prefab.AddOrGet<StorageCapacitySync>();
                sync.PrefabId = target.PrefabId;

                // 为尚未实现 IUserControlledCapacity 的液体/气体存储器（如储液库、小型储液库、储气库）挂载游戏内最大容量限制组件
                if ((target.Category == StorageCategory.Liquid || target.Category == StorageCategory.Gas) &&
                    prefab.GetComponent<IUserControlledCapacity>() == null)
                {
                    prefab.AddOrGet<ReservoirCapacityControl>();
                }

                float scaledCapacity = baseCapacity * GetEffectiveMultiplier(target);
                ApplyCapacityCore(prefab, storage, target.PrefabId, baseCapacity, scaledCapacity, isLiveInstance: false);
            }
        }

        internal static void ApplyToInstance(StorageCapacitySync sync)
        {
            if (sync == null || string.IsNullOrEmpty(sync.PrefabId))
            {
                return;
            }

            if (!DefinitionById.TryGetValue(sync.PrefabId, out StorageTargetDefinition target))
            {
                return;
            }

            Storage storage = FindPrimaryStorage(sync.gameObject);
            if (storage == null)
            {
                return;
            }

            if (!BaseCapacities.TryGetValue(sync.PrefabId, out float baseCapacity) || baseCapacity <= 0f)
            {
                return;
            }

            float scaledCapacity = baseCapacity * GetEffectiveMultiplier(target);
            ApplyCapacityCore(sync.gameObject, storage, sync.PrefabId, baseCapacity, scaledCapacity, isLiveInstance: true);
        }

        private static int GetEffectiveMultiplier(StorageTargetDefinition target)
        {
            StorageCapacityOptions opts = StorageCapacityOptions.Current;
            if (opts == null)
            {
                return 5;
            }

            switch (target.SubGroup)
            {
                case StorageSubGroup.Food:
                    if (!opts.IncludeFoodStorage) return 1;
                    break;
                case StorageSubGroup.Conveyor:
                    if (!opts.IncludeConveyorStorage) return 1;
                    break;
                case StorageSubGroup.Bottler:
                    if (!opts.IncludeBottlers) return 1;
                    break;
                case StorageSubGroup.RocketCargoBay:
                    if (!opts.IncludeRocketCargoBays) return 1;
                    break;
            }

            switch (target.Category)
            {
                case StorageCategory.Solid:
                    return opts.GetClampedSolidMultiplier();
                case StorageCategory.Liquid:
                    return opts.GetClampedLiquidMultiplier();
                case StorageCategory.Gas:
                    return opts.GetClampedGasMultiplier();
                default:
                    return 1;
            }
        }

        private static Storage FindPrimaryStorage(GameObject go)
        {
            if (go == null)
            {
                return null;
            }

            CargoBayCluster clusterBay = go.GetComponent<CargoBayCluster>();
            if (clusterBay != null && clusterBay.storage != null)
            {
                return clusterBay.storage;
            }

            CargoBay legacyBay = go.GetComponent<CargoBay>();
            if (legacyBay != null && legacyBay.storage != null)
            {
                return legacyBay.storage;
            }

            return go.GetComponent<Storage>();
        }

        private static void ApplyCapacityCore(
            GameObject go,
            Storage storage,
            string prefabId,
            float baseCapacity,
            float targetCapacity,
            bool isLiveInstance)
        {
            float previousCapacity = storage.capacityKg;
            storage.capacityKg = targetCapacity;

            // 1. 同步存储砖的 StateMachine.Def.MaxCapacity（决定侧边滑块的最大值）
            StorageTile.Def storageTileDef = go.GetDef<StorageTile.Def>();
            if (storageTileDef != null)
            {
                storageTileDef.MaxCapacity = targetCapacity;
            }

            // 2. 同步木材存储箱等使用 ManualDeliveryKG 的容量与补货阈值
            ManualDeliveryKG manualDelivery = go.GetComponent<ManualDeliveryKG>();
            if (manualDelivery != null)
            {
                manualDelivery.capacity = targetCapacity;
                manualDelivery.refillMass = targetCapacity;
            }

            // 3. 同步管道输入与装瓶/装罐器（储液库、储气库、液体装瓶器、气体装罐器）
            ConduitConsumer conduitConsumer = go.GetComponent<ConduitConsumer>();
            Bottler bottler = go.GetComponent<Bottler>();
            if (bottler != null)
            {
                BaseBottlerUserCapacities.TryGetValue(prefabId, out float baseBottlerUserMax);
                bool defaultUsesFullCapacity = Mathf.Approximately(baseBottlerUserMax, baseCapacity);

                if (!isLiveInstance)
                {
                    if (defaultUsesFullCapacity && BottlerUserMaxCapacityField != null)
                    {
                        BottlerUserMaxCapacityField.SetValue(bottler, targetCapacity);
                        if (conduitConsumer != null)
                        {
                            conduitConsumer.capacityKG = targetCapacity;
                        }
                    }
                }
                else
                {
                    // 已存档的液体装瓶器若仍处于原版默认满额（200 kg），或高于调低后的新上限，自动同步
                    if (bottler.UserMaxCapacity > targetCapacity ||
                        (defaultUsesFullCapacity && Mathf.Approximately(bottler.UserMaxCapacity, baseCapacity)))
                    {
                        bottler.UserMaxCapacity = targetCapacity;
                    }
                }
            }
            else if (conduitConsumer != null)
            {
                ReservoirCapacityControl reservoirCtrl = go.GetComponent<ReservoirCapacityControl>();
                if (isLiveInstance && reservoirCtrl != null)
                {
                    reservoirCtrl.SyncConduitConsumerAndMeter(triggerStorageEvent: false);
                }
                else
                {
                    conduitConsumer.capacityKG = targetCapacity;
                }
            }

            // 4. 同步眼冒金星火箭货舱（CargoBayCluster 的 userMaxCapacity 不通过 Mathf.Min 自动截断）
            CargoBayCluster cargoBayCluster = go.GetComponent<CargoBayCluster>();
            if (cargoBayCluster != null)
            {
                if (!isLiveInstance)
                {
                    CargoBayClusterUserMaxCapacityField?.SetValue(cargoBayCluster, targetCapacity);
                }
                else if (cargoBayCluster.UserMaxCapacity > targetCapacity ||
                         Mathf.Approximately(cargoBayCluster.UserMaxCapacity, baseCapacity) ||
                         Mathf.Approximately(cargoBayCluster.UserMaxCapacity, previousCapacity))
                {
                    cargoBayCluster.UserMaxCapacity = targetCapacity;
                }
            }

            // 5. 若为场上存活建筑且容量发生变更，刷新搬运任务与液位/容量计显示
            if (isLiveInstance && !Mathf.Approximately(previousCapacity, targetCapacity))
            {
                RefreshFilteredStorageIfNeeded(go);
                go.Trigger((int)GameHashes.OnStorageChange, go);
            }
        }

        private static void RefreshFilteredStorageIfNeeded(GameObject go)
        {
            FilteredStorage fs = null;

            StorageLocker locker = go.GetComponent<StorageLocker>();
            if (locker != null && StorageLockerFilteredStorageField != null)
            {
                fs = StorageLockerFilteredStorageField.GetValue(locker) as FilteredStorage;
            }

            if (fs == null)
            {
                RationBox rationBox = go.GetComponent<RationBox>();
                if (rationBox != null && RationBoxFilteredStorageField != null)
                {
                    fs = RationBoxFilteredStorageField.GetValue(rationBox) as FilteredStorage;
                }
            }

            if (fs == null)
            {
                Refrigerator fridge = go.GetComponent<Refrigerator>();
                if (fridge != null && RefrigeratorFilteredStorageField != null)
                {
                    fs = RefrigeratorFilteredStorageField.GetValue(fridge) as FilteredStorage;
                }
            }

            fs?.FilterChanged();
        }
    }

    /// <summary>
    /// 挂载到受管存储建筑 Prefab 上的轻量同步组件，确保新旧存档建筑在生成及配置变更时都能准确应用最新容量倍率。
    /// </summary>
    public sealed class StorageCapacitySync : KMonoBehaviour
    {
        [SerializeField]
        public string PrefabId;

        protected override void OnSpawn()
        {
            base.OnSpawn();

            if (string.IsNullOrEmpty(PrefabId))
            {
                KPrefabID kpid = GetComponent<KPrefabID>();
                if (kpid != null)
                {
                    PrefabId = kpid.PrefabTag.Name;
                }
            }

            StorageCapacityManager.RegisterInstance(this);
            StorageCapacityManager.ApplyToInstance(this);
        }

        protected override void OnCleanUp()
        {
            StorageCapacityManager.UnregisterInstance(this);
            base.OnCleanUp();
        }
    }
}
