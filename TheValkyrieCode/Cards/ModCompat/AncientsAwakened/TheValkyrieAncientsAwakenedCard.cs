using BaseLib.Patches.Content;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace TheValkyrie.TheValkyrieCode.Cards.ModCompat.AncientsAwakened;

public abstract class TheValkyrieAncientsAwakenedCard : TheValkyrieCard
{
    protected TheValkyrieAncientsAwakenedCard(int cost, CardType type, CardRarity rarity, TargetType target, bool library = true, bool auto = false) : base(cost, type, rarity, target, library, auto)
    {
        var ancientsAwakenedType =
            AccessTools.TypeByName("AncientsAwakened.AncientsAwakenedCode.Pools.Mithrix.PerfectedPool");
        if (ancientsAwakenedType != null)
        {
            CustomContentDictionary.AddModel(GetType());
        }
    }
}