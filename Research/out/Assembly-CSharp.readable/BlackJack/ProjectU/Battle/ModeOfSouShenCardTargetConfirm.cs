using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSouShenCardTargetConfirm : ModeBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		int p3;
		List<Grid2D> p4;
		if (p1.SouShenCardTargetData == null)
		{
			Debug.LogError("modeHandler.SouShenCardTargetData==null");
			p1.SetUIState2Default();
		}
		else if (!BattleStaticVar.mainBattle._0024UZC(BattleStaticVar.hostTeamControllerId, p1.SouShenCardTargetData.CardInstanceId, out p3, out p4))
		{
			Debug.LogError("GetSouShenCardPlaceableGrids error");
			p1.SetUIState2Default(BattleUILayoutEnum.SouShenHandCard);
		}
		else
		{
			if (!p4.Contains(p2))
			{
				return;
			}
			if (BattleCardGameHelper.IsSingleTargetCard(BattleStaticVar.hostTeamControllerId, p1.SouShenCardTargetData.CardInstanceId))
			{
				if (Grid2D._0024hFb(p2, p1.SouShenCardTargetData.FirstTarget))
				{
					Singleton<EventManager>.Instance._0024BOb(EventID.SouShenBattlePlayerStartPlayCard, p1.SouShenCardTargetData);
				}
			}
			else if (Grid2D._0024hFb(p2, p1.SouShenCardTargetData.SecondTarget))
			{
				Singleton<EventManager>.Instance._0024BOb(EventID.SouShenBattlePlayerStartPlayCard, p1.SouShenCardTargetData);
			}
		}
	}
}
