using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_WorldBossRank : UIBaseData
{
	public int operationEventCfgId { get; set; }

	public static UD_WorldBossRank Create(int operationEventCfgId)
	{
		UD_WorldBossRank uD_WorldBossRank = ClassPool<UD_WorldBossRank>.Get();
		uD_WorldBossRank.operationEventCfgId = operationEventCfgId;
		return uD_WorldBossRank;
	}

	public override void OnPoolReset()
	{
		operationEventCfgId = 0;
	}
}
