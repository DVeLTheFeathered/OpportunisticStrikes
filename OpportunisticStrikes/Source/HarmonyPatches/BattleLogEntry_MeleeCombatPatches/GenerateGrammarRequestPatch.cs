using HarmonyLib;
using OpportunisticStrikes.Settings;
using Verse;
using Verse.Grammar;

namespace OpportunisticStrikes.HarmonyPatches.BattleLogEntry_MeleeCombatPatches
{
    [HarmonyPatch(typeof(BattleLogEntry_MeleeCombat), "GenerateGrammarRequest")]
    public static class GenerateGrammarRequestPatch
    {
        
        public static void Postfix(BattleLogEntry_MeleeCombat __instance, GrammarRequest __result)
        {
            if (__instance.def == CachedValues.MeleeAttackCombo && OSSettings.MarkOSVerbsInCombatLog)
                __result.Rules.Add(CachedValues.OSRule);
        }

    }
}
