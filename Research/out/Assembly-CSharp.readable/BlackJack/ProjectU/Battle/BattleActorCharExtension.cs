using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public static class BattleActorCharExtension
{
	public static string GetActorHeadIconPath(this BattleActorInfo p1)
	{
		return p1.CharacterInfo.GetCharacterHeadIconPath(p1.BattleActor._0024JJC());
	}
}
