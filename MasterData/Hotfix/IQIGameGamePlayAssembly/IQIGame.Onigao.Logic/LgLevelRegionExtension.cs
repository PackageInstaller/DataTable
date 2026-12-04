using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public static class LgLevelRegionExtension
{
	public static void GetBuffHost(this LevelRegion region, LevelBuffHostType hostType, LevelPlayer player, int tagOrMcid, LevelEntity curEntity, List<BaseLevelFunctionHost> hosts)
	{
		switch (hostType)
		{
		case LevelBuffHostType.Player:
			hosts.Add(player);
			break;
		case LevelBuffHostType.AllHeroes:
		{
			for (int j = 0; j < player.formationHeroes.Count; j++)
			{
				hosts.Add(player.formationHeroes.get_Item(j));
			}
			break;
		}
		case LevelBuffHostType.SingleHero:
			hosts.Add(player.leaderHero);
			break;
		case LevelBuffHostType.Entity:
		{
			List<LevelEntity> list = ListPool<LevelEntity>.Get();
			switch (tagOrMcid)
			{
			case -1:
				region.GetAllEntities(list);
				break;
			case 0:
				list.Add(curEntity);
				break;
			default:
				region.GetEntitiesByTagOrMcid(tagOrMcid, list);
				break;
			}
			for (int i = 0; i < list.Count; i++)
			{
				hosts.Add(list.get_Item(i));
			}
			ListPool<LevelEntity>.Put(list);
			break;
		}
		}
	}
}
