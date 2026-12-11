using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using TheValkyrie.TheValkyrieCode.Powers;

namespace TheValkyrie.TheValkyrieCode.Cards.Uncommon;

public class PullAMuscle : TheValkyrieCard
{
    public PullAMuscle() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithBlock(15, 4);
        WithPower<PullAMusclePower>(5);
        WithTip(typeof(OverexertionPower));
    }
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        await PowerCmd.Apply<PullAMusclePower>(choiceContext, Owner.Creature, DynamicVars["PullAMusclePower"].IntValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
    }
}