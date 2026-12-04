using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UIWorldBossBattleSettlement : UIBaseData
{
	public BattleSettlementData settlementData;

	public UIWorldBossBattleSettlement.WorldBossSettlementData worldBossSettlementData;

	public static UD_UIWorldBossBattleSettlement Create(BattleSettlementData settlementData, UIWorldBossBattleSettlement.WorldBossSettlementData worldBossSettlementData)
	{
		UD_UIWorldBossBattleSettlement uD_UIWorldBossBattleSettlement = ClassPool<UD_UIWorldBossBattleSettlement>.Get();
		uD_UIWorldBossBattleSettlement.settlementData = settlementData;
		uD_UIWorldBossBattleSettlement.worldBossSettlementData = worldBossSettlementData;
		return uD_UIWorldBossBattleSettlement;
	}

	public override void OnPoolReset()
	{
		settlementData = null;
		worldBossSettlementData = null;
	}
}
