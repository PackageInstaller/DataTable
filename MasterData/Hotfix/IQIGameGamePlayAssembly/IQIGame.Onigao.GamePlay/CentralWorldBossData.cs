using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class CentralWorldBossData
{
	public int bossCid;

	public int bossAffix;

	public static CentralWorldBossData Create(CentralWorldBossPOD centralWorldBossPOD)
	{
		CentralWorldBossData centralWorldBossData = new CentralWorldBossData();
		centralWorldBossData.Sync(centralWorldBossPOD);
		return centralWorldBossData;
	}

	public void Sync(CentralWorldBossPOD centralWorldBossPOD)
	{
		bossCid = centralWorldBossPOD.bossCid;
		bossAffix = centralWorldBossPOD.bossAffix;
	}
}
