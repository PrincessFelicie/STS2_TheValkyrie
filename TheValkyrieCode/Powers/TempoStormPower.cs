using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace TheValkyrie.TheValkyrieCode.Powers;

public sealed class TempoStormPower : TheValkyriePower
{
    private class Data
    {
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BoolVar("IsActive", true),
        new ("OverexertionThreshold", 8)
    ];

    protected override object InitInternalData()
    {
        return new Data();
    }
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<OverexertionPower>(),
        HoverTipFactory.FromKeyword(CustomEnum.Bless)
    ];
    
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        await CheckForActivation();
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power is not OverexertionPower) return;
        await CheckForActivation();
    }

    //we use afterenergyreset because it allows us to reset the power before church hymn fires, which uses BeforeHandDraw.
    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player || DynamicVars["IsActive"].BaseValue == 1) //at the start of our turn, reset the power...
            return;
        DynamicVars["IsActive"].BaseValue = 1;
        Flash();
    }

    private async Task CheckForActivation()
    {
        if (Owner.GetPowerAmount<OverexertionPower>() >= DynamicVars["OverexertionThreshold"].BaseValue && DynamicVars["IsActive"].BaseValue == 1)
        {
            Flash();
            DynamicVars["IsActive"].BaseValue = 0;
            await PowerCmd.Apply<DrawCardsAndBlessNextTurnPower>(new ThrowingPlayerChoiceContext(), Owner, Amount, Owner, null);
        }
    }
}