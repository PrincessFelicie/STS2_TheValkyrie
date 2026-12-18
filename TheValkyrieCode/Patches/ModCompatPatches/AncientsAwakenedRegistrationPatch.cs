using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using TheValkyrie.TheValkyrieCode.Cards.Basic;
using TheValkyrie.TheValkyrieCode.Cards.ModCompat.AncientsAwakened;
using TheValkyrie.TheValkyrieCode.Cards.ModCompat.AncientsAwakened.Cards;

namespace TheValkyrie.TheValkyrieCode.Patches.ModCompatPatches;

[HarmonyPatch(typeof(ModelDb), "Init")]
public static class AncientsAwakenedRegistrationPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        if (AncientsAwakenedPerfectedHandler.PerfectedCardPool(null) == null)
            return;

        ModelDb.Card<UnchosenStrike>()
            .AddPerfectedCardForCustomCharacters(
                ModelDb.Card<StrikeValkyrie>()
            );

        MainFile.Logger.Info(
            "[AncientsAwakened X The Valkyrie] Registered Unchosen Strike"
        );
        
        ModelDb.Card<UnchosenDefend>()
            .AddPerfectedCardForCustomCharacters(
                ModelDb.Card<DefendValkyrie>()
            );
        
        MainFile.Logger.Info(
            "[AncientsAwakened X The Valkyrie] Registered Unchosen Defend"
        );
        
        ModelDb.Card<Contredanse>()
            .AddExperimentalCardForCustomCharacters(ModelDb.Character<Character.TheValkyrie>()
            );
        MainFile.Logger.Info(
            "[AncientsAwakened X The Valkyrie] Registered Contredanse"
        );
    }
}