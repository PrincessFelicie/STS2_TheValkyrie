using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace TheValkyrie.TheValkyrieCode.Cards.Common;

public class Birdbrain : TheValkyrieCard
{
    public Birdbrain() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithCards(1);
        WithUpgradingCardTip<ByrdSwoop>();
    }
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CombatState == null) return;
        
        await CommonActions.Draw(this, choiceContext);
        CardModel createdCard = CombatState.CreateCard<ByrdSwoop>(Owner);
        if (IsUpgraded)
            CardCmd.Upgrade(createdCard);
        if (Enchantment != null)
        {
            EnchantmentModel enchantment = Enchantment.CanonicalInstance;
            CardCmd.Enchant(enchantment.ToMutable(), createdCard, Enchantment.Amount);
        }
        if (!play.IsLastInSeries)
            return;
        TransformIntoAfterPlay = createdCard;
    }

    protected override void OnUpgrade()
    {
    }
}