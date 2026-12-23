using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using TheValkyrie.TheValkyrieCode.Utilities;

namespace TheValkyrie.TheValkyrieCode.Powers;

public sealed class DrawCardsAndBlessNextTurnPower : TheValkyriePower
{
    private class Data
    {
    }

    protected override object InitInternalData()
    {
        return new Data();
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new ("RegularDrawCount", 5), //base game has the default start of turn draw count hardcoded to 5 so we make the same assumption
        new BoolVar("RemoveSelfThisTurn", false) //this boolean necessary to handle this power overlapping with other instances of itself. It needs to be instanced because, unlike the standard DrawCardsNextTurnPower, it needs to be removed later down the turn, to give it the time to scan for cards being drawn and to buff them.
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CustomEnum.Bless)];
    
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        return player != Owner.Player || AmountOnTurnStart == 0 ? count : count + Amount;
    }
    
    public override async Task AfterModifyingHandDraw() => DynamicVars["RemoveSelfThisTurn"].BaseValue = 1;
    
    public override async Task AfterCardDrawn(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        if (!fromHandDraw || DynamicVars["RemoveSelfThisTurn"].BaseValue != 1)
            return;
        if (DynamicVars["RegularDrawCount"].BaseValue > 0)
        {
            DynamicVars["RegularDrawCount"].BaseValue--; //ignore the first 5 cards drawn
            return;
        }
        //starting on the 6th card and onwards...
        Flash();
        await BlessCmd.EnchantOrUpgradeEnchant(card);
        await PowerCmd.Decrement(this); //enchant them until you run out
    }
    
    //if we didn't get to enchant all the cards we wanted (e.g. hand was too full to draw cards 6+), we still want to remove this power, and that's where this comes in
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (DynamicVars["RemoveSelfThisTurn"].BaseValue != 1)
            return;
        await PowerCmd.Remove(this);
    }
}