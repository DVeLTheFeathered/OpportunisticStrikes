using DVeLsCommonLibrary;
using UnityEngine;
using Verse;

namespace OpportunisticStrikes.Settings
{
    public class OSMod : Mod
    {
        public static OSSettings settings;

        public OSMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<OSSettings>();
            DCLFeatureManager.RequestFeatures(Content.PackageIdPlayerFacing, DCLFeatureId.CustomDrawStat);
        }

        public override string SettingsCategory()
        {
            return "OpportunisticStrikesModName".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            settings.DoSettingsWindowContents(inRect);
        }
    }
}
