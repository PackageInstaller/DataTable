using System;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;

[Serializable]
public class KiboDuelSimulatorData
{
	public bool isRing;

	public int sceneId;

	public TeamHeroData heroData = new TeamHeroData();

	public TeamEnemyData enemyData = new TeamEnemyData();

	public int tdInfoId = 9001;

	public TDKiboDuelMap GetMapTd()
	{
		return TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(sceneId);
	}
}
