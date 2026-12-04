using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public static class LevelEntityFactory
{
	public static LevelPlayBaseEntity CreateEntity(DynLevelEntity levelEntity)
	{
		if (levelEntity.cfgLevelEntity == null)
		{
			return LevelVirutalEntity.CreateEntity(levelEntity);
		}
		return LevelNormalEntity.CreateEntity(levelEntity);
	}

	public static LevelCharacterEntity CreateEntity(DynLevelHeroEntity dynHeroEntity)
	{
		LevelPlayController levelPlay = Singleton<LevelPlayModule>.Instance.levelPlay;
		if (levelPlay.players.TryGetValue(dynHeroEntity.playerId, out var value))
		{
			bool isMine = dynHeroEntity.playerId == levelPlay.levelPlayer.id;
			return LevelCharacterEntity.CreateEntity(dynHeroEntity, value.GetLeaderHero(), isMine);
		}
		return null;
	}
}
