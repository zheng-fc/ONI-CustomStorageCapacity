using System.Collections.Generic;
using Newtonsoft.Json;
using PeterHan.PLib.Options;
using UnityEngine;

namespace CustomStorageCapacity
{
    [JsonObject(MemberSerialization.OptIn)]
    [ConfigFile(IndentOutput: true, SharedConfigLocation: true)]
    [ModInfo("https://github.com/zheng-fc/ONI-CustomStorageCapacity")]
    public sealed class StorageCapacityOptions : SingletonOptions<StorageCapacityOptions>, IOptions
    {
        private static StorageCapacityOptions current;

        public static StorageCapacityOptions Current => current ?? Instance;

        [Option(
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.SOLID_MULTIPLIER.NAME",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.SOLID_MULTIPLIER.TOOLTIP",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.CATEGORY_MULTIPLIERS")]
        [Limit(1, 20)]
        [JsonProperty]
        public int SolidMultiplier { get; set; } = 5;

        [Option(
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.LIQUID_MULTIPLIER.NAME",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.LIQUID_MULTIPLIER.TOOLTIP",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.CATEGORY_MULTIPLIERS")]
        [Limit(1, 20)]
        [JsonProperty]
        public int LiquidMultiplier { get; set; } = 5;

        [Option(
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.GAS_MULTIPLIER.NAME",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.GAS_MULTIPLIER.TOOLTIP",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.CATEGORY_MULTIPLIERS")]
        [Limit(1, 20)]
        [JsonProperty]
        public int GasMultiplier { get; set; } = 5;

        [Option(
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.INCLUDE_FOOD_STORAGE.NAME",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.INCLUDE_FOOD_STORAGE.TOOLTIP",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.CATEGORY_SCOPE")]
        [JsonProperty]
        public bool IncludeFoodStorage { get; set; } = true;

        [Option(
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.INCLUDE_CONVEYOR_STORAGE.NAME",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.INCLUDE_CONVEYOR_STORAGE.TOOLTIP",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.CATEGORY_SCOPE")]
        [JsonProperty]
        public bool IncludeConveyorStorage { get; set; } = true;

        [Option(
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.INCLUDE_BOTTLERS.NAME",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.INCLUDE_BOTTLERS.TOOLTIP",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.CATEGORY_SCOPE")]
        [JsonProperty]
        public bool IncludeBottlers { get; set; } = true;

        [Option(
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.INCLUDE_ROCKET_CARGO_BAYS.NAME",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.INCLUDE_ROCKET_CARGO_BAYS.TOOLTIP",
            "CustomStorageCapacity.STRINGS.CUSTOMSTORAGECAPACITY.OPTIONS.CATEGORY_SCOPE")]
        [JsonProperty]
        public bool IncludeRocketCargoBays { get; set; } = true;

        public int GetClampedSolidMultiplier() => Mathf.Clamp(SolidMultiplier, 1, 20);
        public int GetClampedLiquidMultiplier() => Mathf.Clamp(LiquidMultiplier, 1, 20);
        public int GetClampedGasMultiplier() => Mathf.Clamp(GasMultiplier, 1, 20);

        public IEnumerable<IOptionsEntry> CreateOptions()
        {
            return null;
        }

        public void OnOptionsChanged()
        {
            current = this;
            StorageCapacityManager.ApplyAllMultipliers();
        }
    }
}
