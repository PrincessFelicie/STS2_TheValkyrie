using BaseLib.Utils.ModInterop;
using MegaCrit.Sts2.Core.Models;

namespace TheValkyrie.TheValkyrieCode.Cards.ModCompat.AncientsAwakened;

[ModInterop("AncientsAwakened", "AncientsAwakened.AncientsAwakenedCode.CrossModCompatability.CustomPerfectedCardExtension")]
public static class AncientsAwakenedPerfectedHandler
{
    public static void AddPerfectedCardForCustomCharacters(this CardModel cardModel, CardModel originalCardModel)
    {
    }

    public static CardPoolModel? PerfectedCardPool(CardPoolModel? optionalFallBack)
    {
        return optionalFallBack;
    }
}