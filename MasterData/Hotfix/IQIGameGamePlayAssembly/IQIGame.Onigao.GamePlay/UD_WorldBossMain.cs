using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_WorldBossMain : UIBaseData
{
	public int operationEventCfgId { get; set; }

	public static UD_WorldBossMain Create(int operationEventCfgId)
	{
		UD_WorldBossMain uD_WorldBossMain = ClassPool<UD_WorldBossMain>.Get();
		uD_WorldBossMain.operationEventCfgId = operationEventCfgId;
		return uD_WorldBossMain;
	}

	public override void OnPoolReset()
	{
		operationEventCfgId = 0;
	}
}
