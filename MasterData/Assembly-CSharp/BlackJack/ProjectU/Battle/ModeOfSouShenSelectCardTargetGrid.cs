using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSouShenSelectCardTargetGrid : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		if (_1.SouShenCardTargetData == null)
		{
			Debug.LogError("modeHandler.SouShenCardTargetData==null");
			_1.SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
			return;
		}
		int cardInstanceId = _1.SouShenCardTargetData.CardInstanceId;
		if (BattleCardGameHelper.IsSingleTargetCard(BattleStaticVar.hostTeamControllerId, cardInstanceId))
		{
			Debug.LogError("卡牌目标为单目标，不应该进入此模式");
			_1.SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
			return;
		}
		Grid2D firstTarget = _1.SouShenCardTargetData.FirstTarget;
		if (!BattleStaticVar.mainBattle._0024suC(BattleStaticVar.hostTeamControllerId, cardInstanceId, firstTarget, out var _, out var _3))
		{
			Debug.LogError("GetSouShenCardPlaceableGrids error");
			_1.SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
		}
		else if (!_3.Contains(_1))
		{
			Debug.Log($"点击到有效格子外 clickGrid:{_1}");
		}
		else if (Grid2D._0024ZEb(firstTarget, _1))
		{
			Debug.Log($"点击到已选择的第一目标格子 clickGrid:{_1}");
		}
		else
		{
			_1.SetUIState2SouShenCardTargetConfirm(BattleStaticVar.hostTeamControllerId, _1, cardInstanceId, _1: false);
		}
	}
}
