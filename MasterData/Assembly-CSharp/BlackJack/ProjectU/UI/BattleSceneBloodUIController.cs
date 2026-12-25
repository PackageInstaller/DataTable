using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleSceneBloodUIController : UIControllerBase
{
	private BattleBase m_curMainBattle;

	private bool m_showAllBloodFlag;

	private int m_botBossActId;

	private readonly Dictionary<int, BloodUIController> m_bloodCtrls = new Dictionary<int, BloodUIController>();

	private readonly List<BloodUIController> m_bloods = new List<BloodUIController>();

	[AutoBind("./ActorBloodPool", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_actorBloodPool;

	[AutoBind("./BossBloodPool", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_bossBloodPool;

	protected void LateUpdate()
	{
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			bloodCtrl.Value.Tick();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_actorBloodPool.Init(OnActorBloodInit);
		m_bossBloodPool.Init(OnBossBloodInit);
		m_curMainBattle = BattleStaticVar.mainBattle;
		m_curMainBattle.EventBigBloodBossChanged += RefreshBigBloodBoss;
		Singleton<EventManager>.Instance._0024xob<int, bool>(EventID.BattleMessage_BattleStarted, OnBattleStarted);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.AddSceneActorBlood, AddSceneBlood);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.RemoveSceneActorBlood, RemoveSceneBlood);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.ShowSceneActorBlood, ShowSceneBlood);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.HideSceneActorBlood, HideSceneBlood);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.UpdateSceneActorBloodState, UpdateSceneBloodState);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.UpdateSceneActorBloodValue, UpdateSceneBloodValue);
		Singleton<EventManager>.Instance._0024xob<int, int>(EventID.PreviewSceneActorBlood, EventOnPreviewSceneActorBlood);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.CancelPreviewSceneActorBlood, EventOnCancelPreviewSceneActorBlood);
		Singleton<EventManager>.Instance._0024Xob<bool, int, int>(EventID.PreviewSceneActorBloodPercentValue, EventOnShowBloodPercentValue);
		Singleton<EventManager>.Instance._0024wob(EventID.BattleMessage_MainBattleStart, EventOnBattleStart);
		Singleton<EventManager>.Instance._0024Xob<int, int, Action>(EventID.SceneActorImmune, EventOnSceneActorImmune);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.BattleEvent_TeamChanged, EventOnActorTeamChange);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.CombatFlow_OnMoveSectionEnd, EventOnMoveSectionEnd);
		Singleton<EventManager>.Instance._0024Wob<bool>(EventID.BaseSceneCameraSwitch, EventOnBaseCameraSwitch);
		Singleton<EventManager>.Instance._0024xob<GameObjectType, bool>(EventID.Timeline_GameObjectHide, EventOnSceneObjectHide);
		Singleton<EventManager>.Instance._0024xob<int, bool>(EventID.PreviewSceneActorCooperateSign, ShowOrHideActorCooperateSymbol);
		Singleton<EventManager>.Instance._0024xob<bool, BloodShowBit>(EventID.Battle_ShowOrHideSceneBloodUI, EventOnShowOrHideBloodUI);
		Singleton<EventManager>.Instance._0024wob(EventID.WithDrawTurnEnd, RefreshAllBufGroupUI);
		Singleton<EventManager>.Instance._0024xob<int, int>(EventID.PreviewSceneActorRideShiChange, EventOnPreviewRiderShi);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.ResetPreviewSceneActorRideShiChange, EventOnResetPreviewRiderShi);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.SceneActorRiderShiChange, EventOnRiderShiChange);
	}

	public override void Clear()
	{
		Singleton<EventManager>.Instance._0024Zob<int, bool>(EventID.BattleMessage_BattleStarted, OnBattleStarted);
		if (m_curMainBattle != null)
		{
			m_curMainBattle.EventBigBloodBossChanged -= RefreshBigBloodBoss;
			m_curMainBattle = null;
		}
		base.Clear();
		Singleton<EventManager>.Instance._0024zob<int>(EventID.AddSceneActorBlood, AddSceneBlood);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.RemoveSceneActorBlood, RemoveSceneBlood);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.ShowSceneActorBlood, ShowSceneBlood);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.HideSceneActorBlood, HideSceneBlood);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.UpdateSceneActorBloodState, UpdateSceneBloodState);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.UpdateSceneActorBloodValue, UpdateSceneBloodValue);
		Singleton<EventManager>.Instance._0024Zob<int, int>(EventID.PreviewSceneActorBlood, EventOnPreviewSceneActorBlood);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.CancelPreviewSceneActorBlood, EventOnCancelPreviewSceneActorBlood);
		Singleton<EventManager>.Instance._0024aOb<bool, int, int>(EventID.PreviewSceneActorBloodPercentValue, EventOnShowBloodPercentValue);
		Singleton<EventManager>.Instance._0024Yob(EventID.BattleMessage_MainBattleStart, EventOnBattleStart);
		Singleton<EventManager>.Instance._0024aOb<int, int, Action>(EventID.SceneActorImmune, EventOnSceneActorImmune);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.BattleEvent_TeamChanged, EventOnActorTeamChange);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.CombatFlow_OnMoveSectionEnd, EventOnMoveSectionEnd);
		Singleton<EventManager>.Instance._0024zob<bool>(EventID.BaseSceneCameraSwitch, EventOnBaseCameraSwitch);
		Singleton<EventManager>.Instance._0024Zob<GameObjectType, bool>(EventID.Timeline_GameObjectHide, EventOnSceneObjectHide);
		Singleton<EventManager>.Instance._0024Zob<int, bool>(EventID.PreviewSceneActorCooperateSign, ShowOrHideActorCooperateSymbol);
		Singleton<EventManager>.Instance._0024Zob<bool, BloodShowBit>(EventID.Battle_ShowOrHideSceneBloodUI, EventOnShowOrHideBloodUI);
		Singleton<EventManager>.Instance._0024Yob(EventID.WithDrawTurnEnd, RefreshAllBufGroupUI);
		Singleton<EventManager>.Instance._0024Zob<int, int>(EventID.PreviewSceneActorRideShiChange, EventOnPreviewRiderShi);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.ResetPreviewSceneActorRideShiChange, EventOnResetPreviewRiderShi);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.SceneActorRiderShiChange, EventOnRiderShiChange);
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			bloodCtrl.Value.Clear();
		}
		m_bloodCtrls.Clear();
	}

	public void ShowOrHideActorSignState(bool p1, BattleActorInfo p2 = null, List<BattleGridInfo4Select> p3 = null, int p4 = -1)
	{
		if (p1)
		{
			foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
			{
				bloodCtrl.Value.UpdatePropertyRelationSymbol(p2, p3, p4);
			}
			return;
		}
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl2 in m_bloodCtrls)
		{
			bloodCtrl2.Value.HidePropertyRelationSymbol();
			bloodCtrl2.Value.UpdateCooperateSymbol(p1: false);
		}
	}

	public void ShowOrHideActorCooperateSymbol(int p1, bool p2)
	{
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			if (bloodCtrl.Key == p1)
			{
				bloodCtrl.Value.UpdateCooperateSymbol(p2);
				break;
			}
		}
	}

	public void ShowOrHideSceneBloodWithBattleEvent(bool p1, List<int> p2 = null)
	{
		if (p2 == null)
		{
			m_showAllBloodFlag = p1;
		}
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			if (p2 != null)
			{
				if (p2.Contains(bloodCtrl.Key))
				{
					if (p1)
					{
						bloodCtrl.Value.RemoveBloodMask(BloodShowBit.BattleEventHide);
					}
					else
					{
						bloodCtrl.Value.AddBloodMask(BloodShowBit.BattleEventHide);
					}
				}
			}
			else if (p1)
			{
				bloodCtrl.Value.RemoveBloodMask(BloodShowBit.BattleEventHide);
			}
			else
			{
				bloodCtrl.Value.AddBloodMask(BloodShowBit.BattleEventHide);
			}
		}
	}

	public bool GetBloodSceneActorShowState(int p1)
	{
		if (BattleStaticVar.mainBattle._0024OWA() > 0 && p1 == m_botBossActId)
		{
			if (BattleUITask.GetUITask() != null)
			{
				BattleUITask.GetUITask().UpdateBossBasicInfo();
			}
			return true;
		}
		if (m_bloodCtrls.TryGetValue(p1, out var value))
		{
			value.UpdateBlood();
			return value.BloodShowState;
		}
		return false;
	}

	public void RefreshAllBufGroupUI()
	{
		foreach (BloodUIController value in m_bloodCtrls.Values)
		{
			if (!BattleSceneActorManager.Instance.GetSceneActor(value.m_actorId).IsDead)
			{
				value.UpdateBuffGroup();
			}
		}
	}

	private void OnBattleStarted(int p1, bool p2)
	{
		if (m_curMainBattle != BattleStaticVar.mainBattle)
		{
			if (m_curMainBattle != null)
			{
				m_curMainBattle.EventBigBloodBossChanged -= RefreshBigBloodBoss;
			}
			m_curMainBattle = BattleStaticVar.mainBattle;
			m_curMainBattle.EventBigBloodBossChanged += RefreshBigBloodBoss;
			m_botBossActId = 0;
			RefreshBigBloodBoss();
		}
	}

	private void RefreshBigBloodBoss()
	{
		int botBossActId = m_botBossActId;
		m_botBossActId = 0;
		if (botBossActId > 0)
		{
			AddSceneBlood(botBossActId);
		}
		int num = BattleStaticVar.mainBattle._0024OWA();
		BattleActorInfo battleActorInfo = ((num > 0) ? BattleActorInfoManager.Instance.GetActor(ControllerId.ControllerId_AI, num, CharInstanceSourceFrom.SourceFrom_None) : null);
		if (battleActorInfo != null)
		{
			RemoveSceneBlood(battleActorInfo.ActorId);
			m_botBossActId = battleActorInfo.ActorId;
		}
	}

	private void AddOrRemoveSceneBlood(bool p1, int p2)
	{
		if (m_botBossActId == p2)
		{
			if (!p1)
			{
				m_botBossActId = 0;
			}
			if (p1)
			{
				return;
			}
		}
		if (p1)
		{
			int num = BattleStaticVar.mainBattle._0024OWA();
			if (num > 0 && m_botBossActId == 0)
			{
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(ControllerId.ControllerId_AI, num, CharInstanceSourceFrom.SourceFrom_None);
				if (actor != null && actor.ActorId == p2)
				{
					m_botBossActId = actor.ActorId;
					return;
				}
			}
			BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(p2) as BattleSceneActor;
			if (battleSceneActor == null)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(p2);
			if (actor2 != null)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(actor2.CharacterId);
				if (configDataCharacterInfo != null && configDataCharacterInfo.IsGiantism)
				{
					flag = true;
				}
				flag2 = actor2._0024Hub();
			}
			if (!m_bloodCtrls.ContainsKey(p2))
			{
				if (flag | flag2)
				{
					m_bloodCtrls.set_Item(p2, m_bossBloodPool.FetchComponent<BloodUIController>());
				}
				else
				{
					m_bloodCtrls.set_Item(p2, m_actorBloodPool.FetchComponent<BloodUIController>());
				}
				m_bloodCtrls.get_Item(p2).Initialize(battleSceneActor);
				SortSceneBlood();
				if (BattleStaticVar.isInCutSceneState || BattleStaticVar.isPerformanceBattle || !m_showAllBloodFlag)
				{
					m_bloodCtrls.get_Item(p2).AddBloodMask(BloodShowBit.BattleEventHide);
				}
			}
		}
		else if (m_bloodCtrls.ContainsKey(p2))
		{
			BloodUIController bloodUIController = m_bloodCtrls.get_Item(p2);
			m_bloodCtrls.Remove(p2);
			m_actorBloodPool.Release(bloodUIController.gameObject, p2: false, p3: true);
			m_bossBloodPool.Release(bloodUIController.gameObject, p2: false, p3: true);
			bloodUIController.Disable();
		}
	}

	private void AddSceneBlood(int p1)
	{
		AddOrRemoveSceneBlood(p1: true, p1);
	}

	private void RemoveSceneBlood(int p1)
	{
		AddOrRemoveSceneBlood(p1: false, p1);
	}

	private void OnActorBloodInit(GameObjectPool.PoolObjHolder p1)
	{
		BloodUIController p2 = GameObjectUtility.AddControllerToGameObject<BloodUIController>(p1.obj);
		p1.AddComponent(p2);
	}

	private void OnBossBloodInit(GameObjectPool.PoolObjHolder p1)
	{
		BloodUIController p2 = GameObjectUtility.AddControllerToGameObject<BloodUIController>(p1.obj);
		p1.AddComponent(p2);
	}

	private void SortSceneBlood()
	{
		m_bloods.Clear();
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			m_bloods.Add(bloodCtrl.Value);
		}
		m_bloods.Sort((BloodUIController p1, BloodUIController p2) => (p1.BloodSortValue != p2.BloodSortValue) ? ((p1.BloodSortValue > p2.BloodSortValue) ? 1 : (-1)) : 0);
		foreach (BloodUIController blood in m_bloods)
		{
			blood.transform.SetAsFirstSibling();
		}
	}

	private void ShowSceneBlood(int p1)
	{
		int num = BattleStaticVar.mainBattle._0024OWA();
		if (num > 0)
		{
			SceneActorBase sceneActorByType = BattleSceneActorManager.Instance.GetSceneActorByType(p1, ActorType.Actor);
			if (sceneActorByType != null && sceneActorByType.BattleActorInfo.CharacterId == num)
			{
				m_botBossActId = p1;
			}
		}
		if (m_bloodCtrls.TryGetValue(p1, out var value))
		{
			value.RemoveBloodMask(BloodShowBit.CastSkillHide);
		}
		else
		{
			AddSceneBlood(p1);
		}
	}

	private void HideSceneBlood(int p1)
	{
		if (m_bloodCtrls.TryGetValue(p1, out var value))
		{
			value.AddBloodMask(BloodShowBit.CastSkillHide);
		}
	}

	private void UpdateSceneBloodState(int p1)
	{
		if (m_bloodCtrls.TryGetValue(p1, out var value))
		{
			value.UpdateBloodState();
		}
	}

	private void UpdateSceneBloodValue(int p1)
	{
		if (m_bloodCtrls.TryGetValue(p1, out var value))
		{
			value.UpdateBlood();
		}
	}

	private void EventOnBattleStart()
	{
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			bloodCtrl.Value.BattleStart();
		}
	}

	private void EventOnMoveSectionEnd(int p1)
	{
		SortSceneBlood();
	}

	private void EventOnSceneActorImmune(int p1, int p2, Action p3)
	{
		if (m_bloodCtrls.TryGetValue(p1, out var value) && value.BloodShowState)
		{
			value.ShowImmune(p3, p2);
		}
		else
		{
			p3?.Invoke();
		}
	}

	private void EventOnActorTeamChange(int p1)
	{
		if (m_bloodCtrls.TryGetValue(p1, out var value))
		{
			value.UpdateBloodState();
		}
	}

	private void EventOnBaseCameraSwitch(bool p1)
	{
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			bloodCtrl.Value.OnBaseCameraSwitch(p1);
		}
	}

	private void EventOnSceneObjectHide(GameObjectType p1, bool p2)
	{
		if (p1 == GameObjectType.SceneActorBlood)
		{
			EventOnShowOrHideBloodUI(!p2, BloodShowBit.TimelineHide);
		}
	}

	private void EventOnShowOrHideBloodUI(bool p1, BloodShowBit p2)
	{
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			if (p1)
			{
				bloodCtrl.Value.RemoveBloodMask(p2);
			}
			else
			{
				bloodCtrl.Value.AddBloodMask(p2);
			}
		}
	}

	private void EventOnPreviewSceneActorBlood(int p1, int p2)
	{
		if (m_bloodCtrls.TryGetValue(p1, out var value))
		{
			value.PreviewSceneBloodChange(p2);
		}
	}

	private void EventOnCancelPreviewSceneActorBlood(int p1)
	{
		if (m_bloodCtrls.TryGetValue(p1, out var value))
		{
			value.CancelPreviewSceneActorBlood();
		}
	}

	private void EventOnShowBloodPercentValue(bool p1, int p2, int p3)
	{
		if (m_bloodCtrls.TryGetValue(p2, out var value))
		{
			value.ShowOrHideBloodPercentText(p1, p3);
		}
	}

	private void EventOnRiderShiChange(int p1)
	{
		if (m_bloodCtrls.TryGetValue(p1, out var value))
		{
			value.UpdateShi(p1: true);
		}
	}

	private void EventOnPreviewRiderShi(int p1, int p2)
	{
		if (m_bloodCtrls.TryGetValue(p1, out var value))
		{
			value.PreviewRiderShi(p2);
		}
	}

	private void EventOnResetPreviewRiderShi(int p1)
	{
		if (m_bloodCtrls.TryGetValue(p1, out var value))
		{
			value.ResetPreviewRiderShi();
		}
	}
}
