using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using TheValkyrie.TheValkyrieCode.Character;
using TheValkyrie.TheValkyrieCode.Extensions;

namespace TheValkyrie.TheValkyrieCode.Cards;

[Pool(typeof(TheValkyrieCardPool))]
public abstract class TheValkyrieCard(int cost, CardType type, CardRarity rarity, TargetType target, bool shouldShowInCardLibrary = true, bool auto = true) :
    ConstructedCardModel(cost, type, rarity, target, shouldShowInCardLibrary, auto)
{
    //Image size:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    
    //uses card_portraits/big/card_name.png as image path
    public override string CustomPortraitPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();
            return ResourceLoader.Exists(path) ? path : "card.png".BigCardImagePath();
        }
    }

    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190

    //Uses card_portraits/card_name.png as image path. These should be smaller images.
    public override string PortraitPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
            return ResourceLoader.Exists(path) ? path : "card.png".CardImagePath();
        }
    }
    
    
    //uses card_portraits/beta/card_name.png as image path
    public override string BetaPortraitPath
    {
        get
        {
            var path = $"beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
            return ResourceLoader.Exists(path) ? path : "beta/card.png".CardImagePath();
        }
    }
}