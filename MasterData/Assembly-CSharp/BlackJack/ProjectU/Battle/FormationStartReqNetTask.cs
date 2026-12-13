using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Battle;

public class FormationStartReqNetTask : BattleNetTaskBase
{
	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFormationArchiveUpdateAck += OnFormationHeroUpdateAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFormationArchiveUpdateAck -= OnFormationHeroUpdateAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		string text = projectUPlayerContext.GamePlayer._0024PeD();
		BattleCamp battleCamp = BattleStaticVar.mainBattle._0024xqC(text);
		int num = BattleStaticVar.mainBattle._0024OXC(battleCamp);
		IList<int> list = BattleStaticVar.mainBattle._0024QSC(text);
		BattleFormationArchiveType formationArchiveType = GameStaticVar.playerContext.GetFormationArchiveType();
		ControllerId controllerId = BattleStaticVar.mainBattle._0024WqC(text)?._0024rHA() ?? BattleStaticVar.hostTeamControllerId;
		List<int> list2 = BattleStaticVar.mainBattle._0024atC(controllerId);
		int num2 = projectUPlayerContext.GamePlayer._0024qfd();
		if (num2 > 0)
		{
			int num3 = list.IndexOf(num2);
			if (num3 >= 0)
			{
				list.set_Item(num3, 0);
			}
			list2.Remove(num2);
		}
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list3 = BattleStaticVar.mainBattle._0024rPC(controllerId);
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list4 = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem item in list3)
		{
			if (!list.Contains(item.m_charId))
			{
				list4.Add(item);
			}
		}
		return projectUPlayerContext.SendBattleFormationUpdateReq(formationArchiveType, list, list2, num, list4);
	}

	private void OnFormationHeroUpdateAck(BattleFormationArchiveUpdateAck _1)
	{
		OnMessageAck(_1.Result);
	}
}
