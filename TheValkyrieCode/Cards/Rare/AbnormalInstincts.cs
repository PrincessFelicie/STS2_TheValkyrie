using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using TheValkyrie.TheValkyrieCode.Cards.Token;
using TheValkyrie.TheValkyrieCode.Powers;

namespace TheValkyrie.TheValkyrieCode.Cards.Rare;

public class AbnormalInstincts : TheValkyrieCard
{
    public AbnormalInstincts() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithVar("AbnormalInstinctsPower", 1); // WithVar instead of WithPower because we don't need a tooltip on the card, the card text says it all
        WithUpgradingCardTip<Peck>();
        WithUpgradingCardTip<ByrdSwoop>();
        WithUpgradingCardTip<GodByrdBlurredPreview>();
        WithTip(typeof(ByrdStrengthPower));
    }
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        PowerModel? power = await PowerCmd.Apply<AbnormalInstinctsPower>(choiceContext, Owner.Creature, DynamicVars["AbnormalInstinctsPower"].IntValue, Owner.Creature, this);
        if (IsUpgraded && power != null)
            power.DynamicVars["PlayedUpgraded"].BaseValue++;
    }

    protected override void OnUpgrade()
    {
    }
}