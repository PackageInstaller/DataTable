using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSouShenCardTargetConfirm : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		int _2;
		List<Grid2D> _3;
		if (_1.SouShenCardTargetData == null)
		{
			Debug.LogError("modeHandler.SouShenCardTargetData==null");
			_1.SetUIState2Default();
		}
		else if (!BattleStaticVar.mainBattle._0024TYC(BattleStaticVar.hostTeamControllerId, _1.SouShenCardTargetData.CardInstanceId, out _2, out _3))
		{
			Debug.LogError("GetSouShenCardPlaceableGrids error");
			_1.SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
		}
		else
		{
			if (!_3.Contains(_1))
			{
				return;
			}
			if (BattleCardGameHelper.IsSingleTargetCard(BattleStaticVar.hostTeamControllerId, _1.SouShenCardTargetData.CardInstanceId))
			{
				if (Grid2D._0024bfb(_1, _1.SouShenCardTargetData.FirstTarget))
				{
					Singleton<EventManager>.Instance._0024VNb(EventID.SouShenBattlePlayerStartPlayCard, _1.SouShenCardTargetData);
				}
			}
			else if (Grid2D._0024bfb(_1, _1.SouShenCardTargetData.SecondTarget))
			{
				Singleton<EventManager>.Instance._0024VNb(EventID.SouShenBattlePlayerStartPlayCard, _1.SouShenCardTargetData);
			}
		}
	}
}
