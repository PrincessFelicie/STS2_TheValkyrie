using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using TheValkyrie.TheValkyrieCode.Powers;

namespace TheValkyrie.TheValkyrieCode.Cards.Uncommon;

public class TempoStorm : TheValkyrieCard
{
    public TempoStorm() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithCards(1, 1);
        WithVar("OverexertionThreshold", 8); //keep in sync with TempoStormPower!
        WithTip(typeof(OverexertionPower));
        WithTip(CustomEnum.Bless);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await PowerCmd.Apply<TempoStormPower>(choiceContext, Owner.Creature, DynamicVars["Cards"].IntValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
    }
}