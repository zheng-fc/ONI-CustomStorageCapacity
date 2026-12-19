using KSerialization;
using UnityEngine;

namespace CustomStorageCapacity
{
    /// <summary>
    /// 为原版储液库、小型储液库、储气库等液体/气体存储建筑提供游戏内「最大存储容量」限制滑块与输入框（IUserControlledCapacity）。
    /// - 滑块拉满时内部记为 PositiveInfinity，方便后续在模组选项中调高倍率时自动跟随扩容；
    /// - 滑块调低时通过 ConduitConsumer.capacityKG 精准限制进液/进气上限，并同步液位计与智能自动化百分比。
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    public sealed class ReservoirCapacityControl : KMonoBehaviour, IUserControlledCapacity
    {
        private static void OnCopySettingsCallback(object target, object data)
        {
            if (target is ReservoirCapacityControl ctrl)
            {
                ctrl.OnCopySettings(data as GameObject);
            }
        }

        [Serialize]
        private float userMaxCapacity = float.PositiveInfinity;

        [MyCmpGet]
        private Storage storage = null;

        [MyCmpGet]
        private ConduitConsumer conduitConsumer = null;

        public float UserMaxCapacity
        {
            get => Mathf.Min(userMaxCapacity, MaxCapacity);
            set
            {
                float max = MaxCapacity;
                float clamped = Mathf.Clamp(value, 0f, max);
                userMaxCapacity = (max > 0f && clamped >= max - 0.5f)
                    ? float.PositiveInfinity
                    : clamped;

                SyncConduitConsumerAndMeter(triggerStorageEvent: true);
            }
        }

        public float AmountStored => storage != null ? storage.MassStored() : 0f;

        public float MinCapacity => 0f;

        public float MaxCapacity => storage != null ? storage.capacityKg : 0f;

        public bool WholeValues => true;

        public LocString CapacityUnits => GameUtil.GetCurrentMassUnit(false);

        public bool ControlEnabled() => true;

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Subscribe((int)GameHashes.CopySettings, OnCopySettingsCallback, this);
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            SyncConduitConsumerAndMeter(triggerStorageEvent: true);
        }

        public void SyncConduitConsumerAndMeter(bool triggerStorageEvent)
        {
            if (storage == null)
            {
                storage = GetComponent<Storage>();
            }
            if (conduitConsumer == null)
            {
                conduitConsumer = GetComponent<ConduitConsumer>();
            }

            if (conduitConsumer != null)
            {
                conduitConsumer.capacityKG = UserMaxCapacity;
            }

            if (triggerStorageEvent && isSpawned)
            {
                Trigger((int)GameHashes.OnStorageChange, gameObject);
            }
        }

        private void OnCopySettings(GameObject sourceGo)
        {
            if (sourceGo == null)
            {
                return;
            }

            ReservoirCapacityControl source = sourceGo.GetComponent<ReservoirCapacityControl>();
            if (source == null)
            {
                return;
            }

            if (float.IsPositiveInfinity(source.userMaxCapacity))
            {
                userMaxCapacity = float.PositiveInfinity;
            }
            else
            {
                userMaxCapacity = Mathf.Clamp(source.userMaxCapacity, 0f, MaxCapacity);
            }

            SyncConduitConsumerAndMeter(triggerStorageEvent: true);
        }
    }
}
