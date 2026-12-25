using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleTeamUIController : UIControllerBase
{
	public const string PrefabResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleTeamUIPrefab.prefab";

	private Dictionary<ControllerId, FormationPlayerInfo> m_players = new Dictionary<ControllerId, FormationPlayerInfo>();

	private List<BattlePlayerUIController> m_playerControllers = new List<BattlePlayerUIController>();

	[AutoBind("./Root/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_content;

	[AutoBind("./Root/PlayerItem", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_playerItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Singleton<EventManager>.Instance._0024Wob<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, OnTeamFormationEnd);
		Singleton<EventManager>.Instance._0024Wob<BattleTeamPlayer>(EventID.Formation_OnTeamCancelFormationConfirm, OnBattleTeamCancelFormationConfirm);
		Singleton<EventManager>.Instance._0024xob<ControllerId, bool>(EventID.Battle_OnBattleTeamControllerGiveUp, OnBattleTeamControllerGiveUp);
		Singleton<EventManager>.Instance._0024xob<ControllerId, bool>(EventID.Battle_OnBattleTeamControllerConnectStatusUpdate, OnBattleTeamControllerConnectStatusUpdate);
		Singleton<EventManager>.Instance._0024xob<ControllerId, bool>(EventID.Battle_OnTeamTrusteeshipStatusChange, OnAutoBattleUIStateChange);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.CombatFlow_OnActorActionEnd, EventOnActionEnd);
		Singleton<EventManager>.Instance._0024wob(EventID.SouShenBattlePlayerInfoChange, EventOnSouShenBattlePlayerInfoChange);
		Singleton<EventManager>.Instance._0024wob(EventID.BattleSceneActorDead, OnSceneActorDead);
		Singleton<EventManager>.Instance._0024Xob<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, BattleTeamActiving);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.BattleActorSelect, BattleActorSelect);
		Singleton<EventManager>.Instance._0024yob<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
		Singleton<EventManager>.Instance._0024xob<ControllerId, EBattleEventID>(EventID.Formation_ReinforceActorChange, UpdateReinforceInfo);
		Singleton<EventManager>.Instance._0024yob<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, UpdateReinforceInfo);
	}

	public override void Clear()
	{
		base.Clear();
		if (m_players != null)
		{
			m_players.Clear();
		}
		if (m_playerControllers != null)
		{
			m_playerControllers.ForEach((BattlePlayerUIController p1) =>
			{
				p1.Clear();
			});
			m_playerControllers.Clear();
		}
		Singleton<EventManager>.Instance._0024zob<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, OnTeamFormationEnd);
		Singleton<EventManager>.Instance._0024zob<BattleTeamPlayer>(EventID.Formation_OnTeamCancelFormationConfirm, OnBattleTeamCancelFormationConfirm);
		Singleton<EventManager>.Instance._0024Zob<ControllerId, bool>(EventID.Battle_OnBattleTeamControllerGiveUp, OnBattleTeamControllerGiveUp);
		Singleton<EventManager>.Instance._0024Zob<ControllerId, bool>(EventID.Battle_OnBattleTeamControllerConnectStatusUpdate, OnBattleTeamControllerConnectStatusUpdate);
		Singleton<EventManager>.Instance._0024Zob<ControllerId, bool>(EventID.Battle_OnTeamTrusteeshipStatusChange, OnAutoBattleUIStateChange);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.CombatFlow_OnActorActionEnd, EventOnActionEnd);
		Singleton<EventManager>.Instance._0024Yob(EventID.SouShenBattlePlayerInfoChange, EventOnSouShenBattlePlayerInfoChange);
		Singleton<EventManager>.Instance._0024Yob(EventID.BattleSceneActorDead, OnSceneActorDead);
		Singleton<EventManager>.Instance._0024aOb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, BattleTeamActiving);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.BattleActorSelect, BattleActorSelect);
		Singleton<EventManager>.Instance._0024AOb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
		Singleton<EventManager>.Instance._0024Zob<ControllerId, EBattleEventID>(EventID.Formation_ReinforceActorChange, UpdateReinforceInfo);
		Singleton<EventManager>.Instance._0024AOb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, UpdateReinforceInfo);
	}

	public void UpdateTeamPlayers()
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		m_players.Clear();
		foreach (ControllerId item in mainBattle._0024BYC(BattleStaticVar.hostTeamCamp))
		{
			FormationPlayerInfo value = mainBattle._0024vyC(item);
			m_players.set_Item(item, value);
		}
		if (!BattleStaticVar.isTeamUpMode)
		{
			BattleCamp p = ((BattleStaticVar.hostTeamCamp == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack);
			foreach (ControllerId item2 in mainBattle._0024BYC(p))
			{
				FormationPlayerInfo value2 = mainBattle._0024vyC(item2);
				m_players.set_Item(item2, value2);
			}
		}
		int num = 0;
		foreach (KeyValuePair<ControllerId, FormationPlayerInfo> player in m_players)
		{
			BattlePlayerUIController battlePlayerUIController;
			if (num < m_playerControllers.Count)
			{
				battlePlayerUIController = m_playerControllers.get_Item(num);
			}
			else
			{
				battlePlayerUIController = GameObjectUtility.AddControllerToGameObject<BattlePlayerUIController>(GameObjectInstanteUtil.Instantiate(m_playerItem, m_content));
				m_playerControllers.Add(battlePlayerUIController);
			}
			battlePlayerUIController.UpdatePlayerInfoState(player.Value.UserId, player.Value.HeadIcon, player.Value.BattleShowIcon, player.Value.Name, player.Value.Level, player.Value.EquipTitleId, player.Key);
			if (BattleStaticVar.isTeamUpMode)
			{
				battlePlayerUIController.SetPlayerSerialNumber(player.Key);
			}
			else
			{
				battlePlayerUIController.SetPlayerActorOrder(player.Key);
			}
			battlePlayerUIController.OnInOutStateChange(BattleStaticVar.isInMainBattleState || mainBattle._0024GYC(player.Key), p2: true);
			battlePlayerUIController.SetFormationReadyState(!BattleStaticVar.isInMainBattleState && mainBattle._0024GYC(player.Key));
			battlePlayerUIController.OnAliveHeroStateChange(mainBattle._0024oVC(player.Key), mainBattle._0024UyC(player.Key));
			battlePlayerUIController.OnOnlineStateChange(mainBattle._0024LEC(player.Key) && !mainBattle._0024gyA(player.Key));
			battlePlayerUIController.OnTrusteeshipStateChange(mainBattle._0024nVC(player.Key)?._0024Bvb() ?? false);
			num++;
		}
	}

	private void BattleTeamActiving(BattleTeamBase p1, bool p2, Action p3)
	{
		if (p2 || m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			playerController.OnInOutStateChange(playerController.CurrentControllerId != p1._0024CiA());
		}
	}

	private void BattleActorSelect(int p1)
	{
		if (m_playerControllers.Count == 0)
		{
			return;
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p1);
		if (actor == null || actor.ControllerId != BattleStaticVar.activeTeam._0024CiA())
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			playerController.OnInOutStateChange(playerController.CurrentControllerId != actor.ControllerId);
			if (playerController.CurrentControllerId == actor.ControllerId)
			{
				playerController.PlayerBattleTimeBegin();
			}
		}
		OnSceneActorDead();
	}

	public void OnSceneActorDead()
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle == null || m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			playerController.OnAliveHeroStateChange(mainBattle._0024oVC(playerController.CurrentControllerId), mainBattle._0024UyC(playerController.CurrentControllerId));
		}
	}

	public void OnTeamFormationEnd(BattleTeamPlayer p1)
	{
		if ((Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.isReportReplay) || m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			if (p1._0024CiA() == playerController.CurrentControllerId)
			{
				playerController.OnInOutStateChange(p1: true);
				playerController.SetFormationReadyState(p1: true);
				break;
			}
		}
	}

	public void OnBattleTeamCancelFormationConfirm(BattleTeamPlayer p1)
	{
		if ((Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.isReportReplay) || m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			if (p1._0024CiA() == playerController.CurrentControllerId)
			{
				playerController.OnInOutStateChange(p1: false);
				playerController.SetFormationReadyState(p1: false);
				break;
			}
		}
	}

	private void EventOnActionEnd(int p1)
	{
		UpdatePlayerTotalDamage();
		UpdateCardBattleInfo();
		UpdateReinforceInfo(ControllerId.ControllerId_None, EBattleEventID.None);
	}

	private void EventOnCampActionStarting(BattleCamp p1, bool p2, bool p3, Action p4)
	{
		UpdatePlayerTotalDamage();
		UpdateCardBattleInfo();
	}

	private void UpdatePlayerTotalDamage()
	{
		if (!BattleHelper._0024vvb())
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			playerController.OnUpdatePlayerTotalDamage();
		}
	}

	private void EventOnSouShenBattlePlayerInfoChange()
	{
		UpdateCardBattleInfo();
	}

	private void UpdateCardBattleInfo()
	{
		if (!BattleHelper._0024Uvb())
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			playerController.OnUpdateCardBattleInfo();
		}
	}

	private void UpdateReinforceInfo(ControllerId p1, EBattleEventID p2)
	{
		if (!ReinforceHelper._0024RVb())
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			playerController.UpdatePlayerReinforceInfo();
		}
	}

	private void UpdateReinforceInfo(BattleCamp p1, bool p2, bool p3, Action p4)
	{
		UpdateReinforceInfo(ControllerId.ControllerId_None, EBattleEventID.None);
	}

	private void OnBattleTeamControllerGiveUp(ControllerId p1, bool p2)
	{
		if (m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			if (p1 == playerController.CurrentControllerId)
			{
				playerController.OnOnlineStateChange(p1: false);
				break;
			}
		}
	}

	private void OnBattleTeamControllerConnectStatusUpdate(ControllerId p1, bool p2)
	{
		if (m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			if (p1 == playerController.CurrentControllerId)
			{
				playerController.OnOnlineStateChange(p2);
				break;
			}
		}
	}

	private void OnAutoBattleUIStateChange(ControllerId p1, bool p2)
	{
		if (m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			if (p1 == playerController.CurrentControllerId)
			{
				playerController.OnTrusteeshipStateChange(p2);
			}
		}
	}
}
