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
		string p = projectUPlayerContext.GamePlayer._0024qkD();
		BattleCamp p2 = BattleStaticVar.mainBattle._0024awC(p);
		int p3 = BattleStaticVar.mainBattle._0024Rdd(p2);
		IList<int> list = BattleStaticVar.mainBattle._0024TyC(p);
		BattleFormationArchiveType formationArchiveType = GameStaticVar.playerContext.GetFormationArchiveType();
		ControllerId p4 = BattleStaticVar.mainBattle._0024ZVC(p)?._0024CiA() ?? BattleStaticVar.hostTeamControllerId;
		List<int> list2 = BattleStaticVar.mainBattle._0024dYC(p4);
		int num = projectUPlayerContext.GamePlayer._0024uKd();
		if (num > 0)
		{
			int num2 = list.IndexOf(num);
			if (num2 >= 0)
			{
				list.set_Item(num2, 0);
			}
			list2.Remove(num);
		}
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list3 = BattleStaticVar.mainBattle._0024pvC(p4);
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list4 = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem item in list3)
		{
			if (!list.Contains(item.m_charId))
			{
				list4.Add(item);
			}
		}
		return projectUPlayerContext.SendBattleFormationUpdateReq(formationArchiveType, list, list2, p3, list4);
	}

	private void OnFormationHeroUpdateAck(BattleFormationArchiveUpdateAck p1)
	{
		OnMessageAck(p1.Result);
	}
}
