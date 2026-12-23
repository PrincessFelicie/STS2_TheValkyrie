using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using TheValkyrie.TheValkyrieCode.Powers;

namespace TheValkyrie.TheValkyrieCode.Cards.Uncommon;

public class FindHopeInDespair : TheValkyrieCard
{
    public FindHopeInDespair() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithVar("HopeInDespairPower", 1);
        WithVar("OverexertionThreshold", 14, -4);
        WithTip(typeof(OverexertionPower));
    }
    
    protected override bool ShouldGlowGoldInternal => IsActive;
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (IsActive)
        {
            await PowerCmd.Apply<HopeInDespairPower>(choiceContext, Owner.Creature, DynamicVars["HopeInDespairPower"].IntValue, Owner.Creature, this);
        }
    }

    private bool IsActive => Owner.Creature.GetPowerAmount<OverexertionPower>() >= DynamicVars["OverexertionThreshold"].IntValue;

    protected override void OnUpgrade()
    {
    }
}