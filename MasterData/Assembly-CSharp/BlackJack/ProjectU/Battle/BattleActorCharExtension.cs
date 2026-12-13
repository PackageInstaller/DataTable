using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public static class BattleActorCharExtension
{
	public static string GetActorHeadIconPath(this BattleActorInfo _1)
	{
		return _1.CharacterInfo.GetCharacterHeadIconPath(_1.BattleActor._0024ReC());
	}
}
