using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using TheValkyrie.TheValkyrieCode.Powers;

namespace TheValkyrie.TheValkyrieCode.Cards.Uncommon;

public class EagleDive : TheValkyrieCard
{
    public EagleDive() : base(3, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
        WithDamage(15, 3);
        WithTip(typeof(OverexertionPower));
        WithVar("OverexertionThreshold", 4);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
    }

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card != this) return false;
        modifiedCost = originalCost - Math.Floor((decimal) Owner.Creature.GetPowerAmount<OverexertionPower>()/DynamicVars["OverexertionThreshold"].IntValue); //the math.Floor & (decimal) aren't necessary, but they avoid the IDE whining about fraction loss
        return true;
    }

    protected override void OnUpgrade()
    {
    }
}