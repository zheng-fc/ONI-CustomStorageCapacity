using System.IO;
using System.Reflection;
using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;
using UnityEngine;

namespace CustomStorageCapacity
{
    public sealed class Mod : UserMod2
    {
        internal static string ModDir { get; private set; }

        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);

            ModDir = !string.IsNullOrEmpty(path)
                ? path
                : Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            PUtil.InitLibrary(false);
            new POptions().RegisterOptions(this, typeof(StorageCapacityOptions));

            STRINGS.RegisterAndLoadTranslations(ModDir);
        }
    }

    [HarmonyPatch(typeof(Localization), nameof(Localization.Initialize))]
    internal static class Patch_Localization_Initialize
    {
        private static void Postfix()
        {
            STRINGS.RegisterAndLoadTranslations(Mod.ModDir);
        }
    }

    /// <summary>
    /// 在全部建筑（含其他 Mod 新增建筑如 MiniLiquidReservoir）Prefab 构建完成后，
    /// 按固体/液体/气体三类配置倍率统一扩容所有目标存储容器。
    /// </summary>
    [HarmonyPatch(typeof(GeneratedBuildings), nameof(GeneratedBuildings.LoadGeneratedBuildings))]
    internal static class Patch_GeneratedBuildings_LoadGeneratedBuildings
    {
        [HarmonyPriority(Priority.Last)]
        private static void Postfix()
        {
            StorageCapacityManager.ApplyToAllPrefabs();
        }
    }

    /// <summary>
    /// 让储液库/储气库的智能自动化信号百分比（0%~100%）相对于玩家在游戏内设定的「最大存储容量」计算。
    /// </summary>
    [HarmonyPatch(typeof(SmartReservoir), nameof(SmartReservoir.PercentFull), MethodType.Getter)]
    internal static class Patch_SmartReservoir_PercentFull
    {
        private static void Postfix(SmartReservoir __instance, ref float __result)
        {
            if (__instance == null)
            {
                return;
            }

            ReservoirCapacityControl ctrl = __instance.GetComponent<ReservoirCapacityControl>();
            if (ctrl == null)
            {
                return;
            }

            float cap = ctrl.UserMaxCapacity;
            float stored = ctrl.AmountStored;
            __result = cap > 0f
                ? Mathf.Clamp01(stored / cap)
                : (stored > 0f ? 1f : 0f);
        }
    }

    /// <summary>
    /// 让储液库/储气库的液位/气压表动画相对于玩家在游戏内设定的「最大存储容量」显示满度。
    /// </summary>
    [HarmonyPatch(typeof(Reservoir), "OnStorageChange")]
    internal static class Patch_Reservoir_OnStorageChange
    {
        private static void Postfix(Reservoir __instance, MeterController ___meter)
        {
            if (__instance == null || ___meter == null)
            {
                return;
            }

            ReservoirCapacityControl ctrl = __instance.GetComponent<ReservoirCapacityControl>();
            if (ctrl == null)
            {
                return;
            }

            float cap = ctrl.UserMaxCapacity;
            float stored = ctrl.AmountStored;
            ___meter.SetPositionPercent(cap > 0f ? Mathf.Clamp01(stored / cap) : 0f);
        }
    }
}
