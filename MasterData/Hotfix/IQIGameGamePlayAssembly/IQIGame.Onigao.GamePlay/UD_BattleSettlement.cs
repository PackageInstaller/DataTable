using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_BattleSettlement : UIBaseData
{
	public BattleSettlementData settlementData;

	public static UD_BattleSettlement Create(BattleSettlementData settlementData)
	{
		UD_BattleSettlement uD_BattleSettlement = ClassPool<UD_BattleSettlement>.Get();
		uD_BattleSettlement.settlementData = settlementData;
		return uD_BattleSettlement;
	}

	public override void OnPoolReset()
	{
		settlementData = null;
	}
}
