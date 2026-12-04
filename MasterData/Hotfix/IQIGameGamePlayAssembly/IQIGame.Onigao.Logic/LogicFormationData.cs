using System.Collections.Generic;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LogicFormationData
{
	public int leaderHeroCid;

	public long leaderHeroId;

	public readonly Dictionary<int, LevelFormationHeroData> heroes = new Dictionary<int, LevelFormationHeroData>(5);

	public LogicFormationData()
	{
	}

	public LogicFormationData(FormationPOD formationPod)
	{
		leaderHeroCid = formationPod.captainHeroCid;
		foreach (KeyValuePair<int, FormationHeroPOD> hero in formationPod.heroes)
		{
			LevelFormationHeroData value = new LevelFormationHeroData(hero.Value)
			{
				isBench = (hero.Key >= 11)
			};
			heroes.set_Item(hero.Key, value);
		}
	}

	public void SyncData(FormationPOD formationPod)
	{
		leaderHeroCid = formationPod.captainHeroCid;
		foreach (KeyValuePair<int, FormationHeroPOD> hero in formationPod.heroes)
		{
			LevelFormationHeroData levelFormationHeroData = heroes.get_Item(hero.Key);
			levelFormationHeroData.id = hero.Value.id;
			levelFormationHeroData.cid = hero.Value.cid;
		}
	}
}
