using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using TheValkyrie.TheValkyrieCode.Powers;

namespace TheValkyrie.TheValkyrieCode.Cards.Uncommon;

public class CloseAndPersonal : TheValkyrieCard
{
    public CloseAndPersonal() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithVar("CloseAndPersonalPower", 34, 16);
        WithTip(typeof(OverexertionPower));
    }
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        CloseAndPersonalPower? power = await PowerCmd.Apply<CloseAndPersonalPower>(choiceContext, Owner.Creature, DynamicVars["CloseAndPersonalPower"].IntValue, Owner.Creature, this);
        if (power == null) return;
        power.DynamicVars["OverexertMult"].BaseValue *= 2;
        power.InvokeSecondAmountChanged();
    }

    protected override void OnUpgrade()
    {
    }
}