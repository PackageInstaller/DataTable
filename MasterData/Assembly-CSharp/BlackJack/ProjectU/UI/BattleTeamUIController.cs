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
		Singleton<EventManager>.Instance._0024nNb<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, OnTeamFormationEnd);
		Singleton<EventManager>.Instance._0024nNb<BattleTeamPlayer>(EventID.Formation_OnTeamCancelFormationConfirm, OnBattleTeamCancelFormationConfirm);
		Singleton<EventManager>.Instance._0024NNb<ControllerId, bool>(EventID.Battle_OnBattleTeamControllerGiveUp, OnBattleTeamControllerGiveUp);
		Singleton<EventManager>.Instance._0024NNb<ControllerId, bool>(EventID.Battle_OnBattleTeamControllerConnectStatusUpdate, OnBattleTeamControllerConnectStatusUpdate);
		Singleton<EventManager>.Instance._0024NNb<ControllerId, bool>(EventID.Battle_OnTeamTrusteeshipStatusChange, OnAutoBattleUIStateChange);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.CombatFlow_OnActorActionEnd, EventOnActionEnd);
		Singleton<EventManager>.Instance._0024MNb(EventID.SouShenBattlePlayerInfoChange, EventOnSouShenBattlePlayerInfoChange);
		Singleton<EventManager>.Instance._0024MNb(EventID.BattleSceneActorDead, OnSceneActorDead);
		Singleton<EventManager>.Instance._0024oNb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, BattleTeamActiving);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.BattleActorSelect, BattleActorSelect);
		Singleton<EventManager>.Instance._0024ONb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
		Singleton<EventManager>.Instance._0024NNb<ControllerId, EBattleEventID>(EventID.Formation_ReinforceActorChange, UpdateReinforceInfo);
		Singleton<EventManager>.Instance._0024ONb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, UpdateReinforceInfo);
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
			m_playerControllers.ForEach((BattlePlayerUIController battlePlayerUIController) =>
			{
				battlePlayerUIController.Clear();
			});
			m_playerControllers.Clear();
		}
		Singleton<EventManager>.Instance._0024PNb<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, OnTeamFormationEnd);
		Singleton<EventManager>.Instance._0024PNb<BattleTeamPlayer>(EventID.Formation_OnTeamCancelFormationConfirm, OnBattleTeamCancelFormationConfirm);
		Singleton<EventManager>.Instance._0024qNb<ControllerId, bool>(EventID.Battle_OnBattleTeamControllerGiveUp, OnBattleTeamControllerGiveUp);
		Singleton<EventManager>.Instance._0024qNb<ControllerId, bool>(EventID.Battle_OnBattleTeamControllerConnectStatusUpdate, OnBattleTeamControllerConnectStatusUpdate);
		Singleton<EventManager>.Instance._0024qNb<ControllerId, bool>(EventID.Battle_OnTeamTrusteeshipStatusChange, OnAutoBattleUIStateChange);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.CombatFlow_OnActorActionEnd, EventOnActionEnd);
		Singleton<EventManager>.Instance._0024pNb(EventID.SouShenBattlePlayerInfoChange, EventOnSouShenBattlePlayerInfoChange);
		Singleton<EventManager>.Instance._0024pNb(EventID.BattleSceneActorDead, OnSceneActorDead);
		Singleton<EventManager>.Instance._0024QNb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, BattleTeamActiving);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.BattleActorSelect, BattleActorSelect);
		Singleton<EventManager>.Instance._0024rNb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
		Singleton<EventManager>.Instance._0024qNb<ControllerId, EBattleEventID>(EventID.Formation_ReinforceActorChange, UpdateReinforceInfo);
		Singleton<EventManager>.Instance._0024rNb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, UpdateReinforceInfo);
	}

	public void UpdateTeamPlayers()
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		m_players.Clear();
		foreach (ControllerId item in mainBattle._0024YSC(BattleStaticVar.hostTeamCamp))
		{
			FormationPlayerInfo value = mainBattle._0024sSC(item);
			m_players.set_Item(item, value);
		}
		if (!BattleStaticVar.isTeamUpMode)
		{
			BattleCamp battleCamp = ((BattleStaticVar.hostTeamCamp == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack);
			foreach (ControllerId item2 in mainBattle._0024YSC(battleCamp))
			{
				FormationPlayerInfo value2 = mainBattle._0024sSC(item2);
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
			battlePlayerUIController.OnInOutStateChange(BattleStaticVar.isInMainBattleState || mainBattle._0024DtC(player.Key), _1: true);
			battlePlayerUIController.SetFormationReadyState(!BattleStaticVar.isInMainBattleState && mainBattle._0024DtC(player.Key));
			battlePlayerUIController.OnAliveHeroStateChange(mainBattle._0024lqC(player.Key), mainBattle._0024RSC(player.Key));
			battlePlayerUIController.OnOnlineStateChange(mainBattle._0024Uzc(player.Key) && !mainBattle._0024KXA(player.Key));
			battlePlayerUIController.OnTrusteeshipStateChange(mainBattle._0024kqC(player.Key)?._0024Pub() ?? false);
			num++;
		}
	}

	private void BattleTeamActiving(BattleTeamBase _1, bool _1, Action _1)
	{
		if (_1 || m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			playerController.OnInOutStateChange(playerController.CurrentControllerId != _1._0024rHA());
		}
	}

	private void BattleActorSelect(int _1)
	{
		if (m_playerControllers.Count == 0)
		{
			return;
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
		if (actor == null || actor.ControllerId != BattleStaticVar.activeTeam._0024rHA())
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
			playerController.OnAliveHeroStateChange(mainBattle._0024lqC(playerController.CurrentControllerId), mainBattle._0024RSC(playerController.CurrentControllerId));
		}
	}

	public void OnTeamFormationEnd(BattleTeamPlayer _1)
	{
		if ((Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.isReportReplay) || m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			if (_1._0024rHA() == playerController.CurrentControllerId)
			{
				playerController.OnInOutStateChange(true, false);
				playerController.SetFormationReadyState(_1: true);
				break;
			}
		}
	}

	public void OnBattleTeamCancelFormationConfirm(BattleTeamPlayer _1)
	{
		if ((Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.isReportReplay) || m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			if (_1._0024rHA() == playerController.CurrentControllerId)
			{
				playerController.OnInOutStateChange(false, false);
				playerController.SetFormationReadyState(_1: false);
				break;
			}
		}
	}

	private void EventOnActionEnd(int _1)
	{
		UpdatePlayerTotalDamage();
		UpdateCardBattleInfo();
		UpdateReinforceInfo(ControllerId.ControllerId_None, EBattleEventID.None);
	}

	private void EventOnCampActionStarting(BattleCamp _1, bool _1, bool _1, Action _1)
	{
		UpdatePlayerTotalDamage();
		UpdateCardBattleInfo();
	}

	private void UpdatePlayerTotalDamage()
	{
		if (!BattleHelper._0024jUb())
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
		if (!BattleHelper._0024IUb())
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			playerController.OnUpdateCardBattleInfo();
		}
	}

	private void UpdateReinforceInfo(ControllerId _1, EBattleEventID _1)
	{
		if (!ReinforceHelper._0024Fvb())
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			playerController.UpdatePlayerReinforceInfo();
		}
	}

	private void UpdateReinforceInfo(BattleCamp _1, bool _1, bool _1, Action _1)
	{
		UpdateReinforceInfo(ControllerId.ControllerId_None, EBattleEventID.None);
	}

	private void OnBattleTeamControllerGiveUp(ControllerId _1, bool _1)
	{
		if (m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			if (_1 == playerController.CurrentControllerId)
			{
				playerController.OnOnlineStateChange(_1: false);
				break;
			}
		}
	}

	private void OnBattleTeamControllerConnectStatusUpdate(ControllerId _1, bool _1)
	{
		if (m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			if (_1 == playerController.CurrentControllerId)
			{
				playerController.OnOnlineStateChange(_1);
				break;
			}
		}
	}

	private void OnAutoBattleUIStateChange(ControllerId _1, bool _1)
	{
		if (m_playerControllers.Count == 0)
		{
			return;
		}
		foreach (BattlePlayerUIController playerController in m_playerControllers)
		{
			if (_1 == playerController.CurrentControllerId)
			{
				playerController.OnTrusteeshipStateChange(_1);
			}
		}
	}
}
