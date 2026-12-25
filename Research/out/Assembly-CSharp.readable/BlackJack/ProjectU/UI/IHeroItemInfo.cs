using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public interface IHeroItemInfo
{
	int CharId { get; }

	Rarity HeroRarity { get; }

	ActorSign HeroProperty { get; }

	Sprite HeroPropertyIcon { get; }

	Sprite JobIcon { get; }

	Sprite BattleJobIcon { get; }

	Sprite HeroIcon { get; }

	string HeroName { get; }

	int HeroStar { get; }

	HeroItemState HeroItemState { get; }

	CareerType heroCareerType { get; }
}
