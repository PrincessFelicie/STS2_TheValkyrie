using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheValkyrie.TheValkyrieCode.Cards.Token;
using TheValkyrie.TheValkyrieCode.Utilities;

namespace TheValkyrie.TheValkyrieCode.Powers;

public sealed class ChurchHymnPower : TheValkyriePower
{
    private class Data
    {
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<OverexertionPower>(2)
    ];

    protected override object InitInternalData()
    {
        return new Data();
    }
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            if (Owner.Player != null) return [CustomHoverTipFactory.FromCombatSmiteWithEnchant(Owner.Player)];
            return [HoverTipFactory.FromCard<Smite>()];
        }
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeHandDraw(
        Player player,
        PlayerChoiceContext choiceContext,
        ICombatState combatState)
    {
        if (player != Owner.Player)
            return;
        Flash();
        await Smite.CreateInHand(Owner.Player, Amount, combatState);
        await PowerCmd.Apply<OverexertionPower>(choiceContext, Owner, Amount*DynamicVars["OverexertionPower"].BaseValue, Owner, null, true);
    }
}