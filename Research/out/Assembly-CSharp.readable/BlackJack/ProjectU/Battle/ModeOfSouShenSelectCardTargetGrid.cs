using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSouShenSelectCardTargetGrid : ModeBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		if (p1.SouShenCardTargetData == null)
		{
			Debug.LogError("modeHandler.SouShenCardTargetData==null");
			p1.SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
			return;
		}
		int cardInstanceId = p1.SouShenCardTargetData.CardInstanceId;
		if (BattleCardGameHelper.IsSingleTargetCard(BattleStaticVar.hostTeamControllerId, cardInstanceId))
		{
			Debug.LogError("卡牌目标为单目标，不应该进入此模式");
			p1.SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
			return;
		}
		Grid2D firstTarget = p1.SouShenCardTargetData.FirstTarget;
		if (!BattleStaticVar.mainBattle._0024vZC(BattleStaticVar.hostTeamControllerId, cardInstanceId, firstTarget, out var _, out var p4))
		{
			Debug.LogError("GetSouShenCardPlaceableGrids error");
			p1.SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
		}
		else if (!p4.Contains(p2))
		{
			Debug.Log($"点击到有效格子外 clickGrid:{p2}");
		}
		else if (Grid2D._0024hFb(firstTarget, p2))
		{
			Debug.Log($"点击到已选择的第一目标格子 clickGrid:{p2}");
		}
		else
		{
			p1.SetUIState2SouShenCardTargetConfirm(BattleStaticVar.hostTeamControllerId, p2, cardInstanceId, p4: false);
		}
	}
}
