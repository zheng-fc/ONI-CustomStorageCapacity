using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace CustomStorageCapacity
{
    public static class STRINGS
    {
        public static class CUSTOMSTORAGECAPACITY
        {
            public static class OPTIONS
            {
                public static LocString CATEGORY_MULTIPLIERS = "Capacity Multipliers (1x-20x)";
                public static LocString CATEGORY_SCOPE = "Scope Filters";

                public static class SOLID_MULTIPLIER
                {
                    public static LocString NAME = "Solid Storage Capacity Multiplier";
                    public static LocString TOOLTIP =
                        "Set the capacity multiplier for solid storage containers (1x-20x, default 5x).\nCovers Storage Bins, Smart Storage Bins, Storage Tiles, Automatic Dispensers, Wood Storage, plus enabled Food, Conveyor, and Rocket Solid Cargo Bays below.";
                }

                public static class LIQUID_MULTIPLIER
                {
                    public static LocString NAME = "Liquid Storage Capacity Multiplier";
                    public static LocString TOOLTIP =
                        "Set the capacity multiplier for liquid storage containers (1x-20x, default 5x).\nCovers Liquid Reservoirs, Mini Liquid Reservoirs (MiniLiquidReservoir), plus enabled Liquid Bottlers and Rocket Liquid Cargo Bays below.";
                }

                public static class GAS_MULTIPLIER
                {
                    public static LocString NAME = "Gas Storage Capacity Multiplier";
                    public static LocString TOOLTIP =
                        "Set the capacity multiplier for gas storage containers (1x-20x, default 5x).\nCovers Gas Reservoirs, plus enabled Gas Canister Fillers and Rocket Gas Cargo Bays below.";
                }

                public static class INCLUDE_FOOD_STORAGE
                {
                    public static LocString NAME = "Include Food Storage";
                    public static LocString TOOLTIP =
                        "When enabled, Ration Boxes, Refrigerators, and Mini Fridges also scale with the Solid Storage Capacity Multiplier.";
                }

                public static class INCLUDE_CONVEYOR_STORAGE
                {
                    public static LocString NAME = "Include Conveyor Storage";
                    public static LocString TOOLTIP =
                        "When enabled, Conveyor Loaders and Conveyor Receptacles also scale with the Solid Storage Capacity Multiplier.";
                }

                public static class INCLUDE_BOTTLERS
                {
                    public static LocString NAME = "Include Bottlers & Canister Fillers";
                    public static LocString TOOLTIP =
                        "When enabled, Liquid Bottlers and Gas Canister Fillers also scale with the Liquid and Gas multipliers respectively.";
                }

                public static class INCLUDE_ROCKET_CARGO_BAYS
                {
                    public static LocString NAME = "Include Rocket Cargo Bays";
                    public static LocString TOOLTIP =
                        "When enabled, Solid, Liquid, and Gas Rocket Cargo Bays also scale with their respective multipliers.";
                }
            }
        }

        private static bool keysRegistered;

        public static void RegisterAndLoadTranslations(string modDir)
        {
            if (!keysRegistered)
            {
                Localization.RegisterForTranslation(typeof(STRINGS));
                keysRegistered = true;
            }

            RewriteStrings(typeof(STRINGS));

            if (string.IsNullOrEmpty(modDir))
            {
                return;
            }

            Localization.Locale locale = Localization.GetLocale();
            if (locale == null)
            {
                return;
            }

            string translationsDir = Path.Combine(modDir, "translations");
            string poPath = null;

            if (!string.IsNullOrEmpty(locale.Code))
            {
                string exactPath = Path.Combine(translationsDir, locale.Code + ".po");
                if (File.Exists(exactPath))
                {
                    poPath = exactPath;
                }
            }

            if (poPath == null &&
                (locale.Lang == Localization.Language.Chinese ||
                 (!string.IsNullOrEmpty(locale.Code) &&
                  locale.Code.StartsWith("zh", StringComparison.OrdinalIgnoreCase))))
            {
                string zhPath = Path.Combine(translationsDir, "zh.po");
                if (File.Exists(zhPath))
                {
                    poPath = zhPath;
                }
            }

            if (poPath != null)
            {
                Dictionary<string, string> loadedStrings = Localization.LoadStringsFile(poPath, false);
                if (loadedStrings != null && loadedStrings.Count > 0)
                {
                    Localization.OverloadStrings(loadedStrings);
                    RewriteStrings(typeof(STRINGS));
                    Debug.Log($"[CustomStorageCapacity] Loaded {loadedStrings.Count} translations from {poPath}");
                }
            }
        }

        private static void RewriteStrings(Type rootType)
        {
            FieldInfo[] fields = rootType.GetFields(BindingFlags.Public | BindingFlags.Static);
            for (int i = 0; i < fields.Length; i++)
            {
                FieldInfo field = fields[i];
                if (field.FieldType == typeof(LocString) &&
                    field.GetValue(null) is LocString loc &&
                    !string.IsNullOrEmpty(loc.key.String))
                {
                    Strings.Add(loc.key.String, loc.text);
                }
            }

            Type[] nestedTypes = rootType.GetNestedTypes(BindingFlags.Public);
            for (int i = 0; i < nestedTypes.Length; i++)
            {
                RewriteStrings(nestedTypes[i]);
            }
        }
    }
}
