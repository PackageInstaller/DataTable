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
		Singleton<EventManager>.Instance._0024NNb<int, bool>(EventID.BattleMessage_BattleStarted, OnBattleStarted);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.AddSceneActorBlood, AddSceneBlood);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.RemoveSceneActorBlood, RemoveSceneBlood);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.ShowSceneActorBlood, ShowSceneBlood);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.HideSceneActorBlood, HideSceneBlood);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.UpdateSceneActorBloodState, UpdateSceneBloodState);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.UpdateSceneActorBloodValue, UpdateSceneBloodValue);
		Singleton<EventManager>.Instance._0024NNb<int, int>(EventID.PreviewSceneActorBlood, EventOnPreviewSceneActorBlood);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.CancelPreviewSceneActorBlood, EventOnCancelPreviewSceneActorBlood);
		Singleton<EventManager>.Instance._0024oNb<bool, int, int>(EventID.PreviewSceneActorBloodPercentValue, EventOnShowBloodPercentValue);
		Singleton<EventManager>.Instance._0024MNb(EventID.BattleMessage_MainBattleStart, EventOnBattleStart);
		Singleton<EventManager>.Instance._0024oNb<int, int, Action>(EventID.SceneActorImmune, EventOnSceneActorImmune);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.BattleEvent_TeamChanged, EventOnActorTeamChange);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.CombatFlow_OnMoveSectionEnd, EventOnMoveSectionEnd);
		Singleton<EventManager>.Instance._0024nNb<bool>(EventID.BaseSceneCameraSwitch, EventOnBaseCameraSwitch);
		Singleton<EventManager>.Instance._0024NNb<GameObjectType, bool>(EventID.Timeline_GameObjectHide, EventOnSceneObjectHide);
		Singleton<EventManager>.Instance._0024NNb<int, bool>(EventID.PreviewSceneActorCooperateSign, ShowOrHideActorCooperateSymbol);
		Singleton<EventManager>.Instance._0024NNb<bool, BloodShowBit>(EventID.Battle_ShowOrHideSceneBloodUI, EventOnShowOrHideBloodUI);
		Singleton<EventManager>.Instance._0024MNb(EventID.WithDrawTurnEnd, RefreshAllBufGroupUI);
		Singleton<EventManager>.Instance._0024NNb<int, int>(EventID.PreviewSceneActorRideShiChange, EventOnPreviewRiderShi);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.ResetPreviewSceneActorRideShiChange, EventOnResetPreviewRiderShi);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.SceneActorRiderShiChange, EventOnRiderShiChange);
	}

	public override void Clear()
	{
		Singleton<EventManager>.Instance._0024qNb<int, bool>(EventID.BattleMessage_BattleStarted, OnBattleStarted);
		if (m_curMainBattle != null)
		{
			m_curMainBattle.EventBigBloodBossChanged -= RefreshBigBloodBoss;
			m_curMainBattle = null;
		}
		base.Clear();
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.AddSceneActorBlood, AddSceneBlood);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.RemoveSceneActorBlood, RemoveSceneBlood);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.ShowSceneActorBlood, ShowSceneBlood);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.HideSceneActorBlood, HideSceneBlood);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.UpdateSceneActorBloodState, UpdateSceneBloodState);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.UpdateSceneActorBloodValue, UpdateSceneBloodValue);
		Singleton<EventManager>.Instance._0024qNb<int, int>(EventID.PreviewSceneActorBlood, EventOnPreviewSceneActorBlood);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.CancelPreviewSceneActorBlood, EventOnCancelPreviewSceneActorBlood);
		Singleton<EventManager>.Instance._0024QNb<bool, int, int>(EventID.PreviewSceneActorBloodPercentValue, EventOnShowBloodPercentValue);
		Singleton<EventManager>.Instance._0024pNb(EventID.BattleMessage_MainBattleStart, EventOnBattleStart);
		Singleton<EventManager>.Instance._0024QNb<int, int, Action>(EventID.SceneActorImmune, EventOnSceneActorImmune);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.BattleEvent_TeamChanged, EventOnActorTeamChange);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.CombatFlow_OnMoveSectionEnd, EventOnMoveSectionEnd);
		Singleton<EventManager>.Instance._0024PNb<bool>(EventID.BaseSceneCameraSwitch, EventOnBaseCameraSwitch);
		Singleton<EventManager>.Instance._0024qNb<GameObjectType, bool>(EventID.Timeline_GameObjectHide, EventOnSceneObjectHide);
		Singleton<EventManager>.Instance._0024qNb<int, bool>(EventID.PreviewSceneActorCooperateSign, ShowOrHideActorCooperateSymbol);
		Singleton<EventManager>.Instance._0024qNb<bool, BloodShowBit>(EventID.Battle_ShowOrHideSceneBloodUI, EventOnShowOrHideBloodUI);
		Singleton<EventManager>.Instance._0024pNb(EventID.WithDrawTurnEnd, RefreshAllBufGroupUI);
		Singleton<EventManager>.Instance._0024qNb<int, int>(EventID.PreviewSceneActorRideShiChange, EventOnPreviewRiderShi);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.ResetPreviewSceneActorRideShiChange, EventOnResetPreviewRiderShi);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.SceneActorRiderShiChange, EventOnRiderShiChange);
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			bloodCtrl.Value.Clear();
		}
		m_bloodCtrls.Clear();
	}

	public void ShowOrHideActorSignState(bool _1, BattleActorInfo _1 = null, List<BattleGridInfo4Select> _1 = null, int _1 = -1)
	{
		if (_1)
		{
			foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
			{
				bloodCtrl.Value.UpdatePropertyRelationSymbol(_1, _1, _1);
			}
			return;
		}
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl2 in m_bloodCtrls)
		{
			bloodCtrl2.Value.HidePropertyRelationSymbol();
			bloodCtrl2.Value.UpdateCooperateSymbol(_1: false);
		}
	}

	public void ShowOrHideActorCooperateSymbol(int _1, bool _1)
	{
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			if (bloodCtrl.Key == _1)
			{
				bloodCtrl.Value.UpdateCooperateSymbol(_1);
				break;
			}
		}
	}

	public void ShowOrHideSceneBloodWithBattleEvent(bool _1, List<int> _1 = null)
	{
		if (_1 == null)
		{
			m_showAllBloodFlag = _1;
		}
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			if (_1 != null)
			{
				if (_1.Contains(bloodCtrl.Key))
				{
					if (_1)
					{
						bloodCtrl.Value.RemoveBloodMask(BloodShowBit.BattleEventHide);
					}
					else
					{
						bloodCtrl.Value.AddBloodMask(BloodShowBit.BattleEventHide);
					}
				}
			}
			else if (_1)
			{
				bloodCtrl.Value.RemoveBloodMask(BloodShowBit.BattleEventHide);
			}
			else
			{
				bloodCtrl.Value.AddBloodMask(BloodShowBit.BattleEventHide);
			}
		}
	}

	public bool GetBloodSceneActorShowState(int _1)
	{
		if (BattleStaticVar.mainBattle._0024twA() > 0 && _1 == m_botBossActId)
		{
			if (BattleUITask.GetUITask() != null)
			{
				BattleUITask.GetUITask().UpdateBossBasicInfo();
			}
			return true;
		}
		if (m_bloodCtrls.TryGetValue(_1, out var value))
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

	private void OnBattleStarted(int _1, bool _1)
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
		int num = BattleStaticVar.mainBattle._0024twA();
		BattleActorInfo battleActorInfo = ((num > 0) ? BattleActorInfoManager.Instance.GetActor(ControllerId.ControllerId_AI, num, CharInstanceSourceFrom.SourceFrom_None) : null);
		if (battleActorInfo != null)
		{
			RemoveSceneBlood(battleActorInfo.ActorId);
			m_botBossActId = battleActorInfo.ActorId;
		}
	}

	private void AddOrRemoveSceneBlood(bool _1, int _1)
	{
		if (m_botBossActId == _1)
		{
			if (!_1)
			{
				m_botBossActId = 0;
			}
			if (_1)
			{
				return;
			}
		}
		if (_1)
		{
			int num = BattleStaticVar.mainBattle._0024twA();
			if (num > 0 && m_botBossActId == 0)
			{
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(ControllerId.ControllerId_AI, num, CharInstanceSourceFrom.SourceFrom_None);
				if (actor != null && actor.ActorId == _1)
				{
					m_botBossActId = actor.ActorId;
					return;
				}
			}
			BattleSceneActor battleSceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1) as BattleSceneActor;
			if (battleSceneActor == null)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(_1);
			if (actor2 != null)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(actor2.CharacterId);
				if (configDataCharacterInfo != null && configDataCharacterInfo.IsGiantism)
				{
					flag = true;
				}
				flag2 = actor2._0024Vtb();
			}
			if (!m_bloodCtrls.ContainsKey(_1))
			{
				if (flag | flag2)
				{
					m_bloodCtrls.set_Item(_1, m_bossBloodPool.FetchComponent<BloodUIController>());
				}
				else
				{
					m_bloodCtrls.set_Item(_1, m_actorBloodPool.FetchComponent<BloodUIController>());
				}
				m_bloodCtrls.get_Item(_1).Initialize(battleSceneActor);
				SortSceneBlood();
				if (BattleStaticVar.isInCutSceneState || BattleStaticVar.isPerformanceBattle || !m_showAllBloodFlag)
				{
					m_bloodCtrls.get_Item(_1).AddBloodMask(BloodShowBit.BattleEventHide);
				}
			}
		}
		else if (m_bloodCtrls.ContainsKey(_1))
		{
			BloodUIController bloodUIController = m_bloodCtrls.get_Item(_1);
			m_bloodCtrls.Remove(_1);
			m_actorBloodPool.Release(bloodUIController.gameObject, false, true);
			m_bossBloodPool.Release(bloodUIController.gameObject, false, true);
			bloodUIController.Disable();
		}
	}

	private void AddSceneBlood(int _1)
	{
		AddOrRemoveSceneBlood(_1: true, _1);
	}

	private void RemoveSceneBlood(int _1)
	{
		AddOrRemoveSceneBlood(_1: false, _1);
	}

	private void OnActorBloodInit(GameObjectPool.PoolObjHolder _1)
	{
		BloodUIController bloodUIController = GameObjectUtility.AddControllerToGameObject<BloodUIController>(_1.obj);
		_1.AddComponent(bloodUIController);
	}

	private void OnBossBloodInit(GameObjectPool.PoolObjHolder _1)
	{
		BloodUIController bloodUIController = GameObjectUtility.AddControllerToGameObject<BloodUIController>(_1.obj);
		_1.AddComponent(bloodUIController);
	}

	private void SortSceneBlood()
	{
		m_bloods.Clear();
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			m_bloods.Add(bloodCtrl.Value);
		}
		m_bloods.Sort((BloodUIController bloodUIController, BloodUIController bloodUIController2) => (bloodUIController.BloodSortValue != bloodUIController2.BloodSortValue) ? ((bloodUIController.BloodSortValue > bloodUIController2.BloodSortValue) ? 1 : (-1)) : 0);
		foreach (BloodUIController blood in m_bloods)
		{
			blood.transform.SetAsFirstSibling();
		}
	}

	private void ShowSceneBlood(int _1)
	{
		int num = BattleStaticVar.mainBattle._0024twA();
		if (num > 0)
		{
			SceneActorBase sceneActorByType = BattleSceneActorManager.Instance.GetSceneActorByType(_1, ActorType.Actor);
			if (sceneActorByType != null && sceneActorByType.BattleActorInfo.CharacterId == num)
			{
				m_botBossActId = _1;
			}
		}
		if (m_bloodCtrls.TryGetValue(_1, out var value))
		{
			value.RemoveBloodMask(BloodShowBit.CastSkillHide);
		}
		else
		{
			AddSceneBlood(_1);
		}
	}

	private void HideSceneBlood(int _1)
	{
		if (m_bloodCtrls.TryGetValue(_1, out var value))
		{
			value.AddBloodMask(BloodShowBit.CastSkillHide);
		}
	}

	private void UpdateSceneBloodState(int _1)
	{
		if (m_bloodCtrls.TryGetValue(_1, out var value))
		{
			value.UpdateBloodState();
		}
	}

	private void UpdateSceneBloodValue(int _1)
	{
		if (m_bloodCtrls.TryGetValue(_1, out var value))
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

	private void EventOnMoveSectionEnd(int _1)
	{
		SortSceneBlood();
	}

	private void EventOnSceneActorImmune(int _1, int _1, Action _1)
	{
		if (m_bloodCtrls.TryGetValue(_1, out var value) && value.BloodShowState)
		{
			value.ShowImmune(_1, _1);
		}
		else
		{
			_1?.Invoke();
		}
	}

	private void EventOnActorTeamChange(int _1)
	{
		if (m_bloodCtrls.TryGetValue(_1, out var value))
		{
			value.UpdateBloodState();
		}
	}

	private void EventOnBaseCameraSwitch(bool _1)
	{
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			bloodCtrl.Value.OnBaseCameraSwitch(_1);
		}
	}

	private void EventOnSceneObjectHide(GameObjectType _1, bool _1)
	{
		if (_1 == GameObjectType.SceneActorBlood)
		{
			EventOnShowOrHideBloodUI(!_1, BloodShowBit.TimelineHide);
		}
	}

	private void EventOnShowOrHideBloodUI(bool _1, BloodShowBit _1)
	{
		foreach (KeyValuePair<int, BloodUIController> bloodCtrl in m_bloodCtrls)
		{
			if (_1)
			{
				bloodCtrl.Value.RemoveBloodMask(_1);
			}
			else
			{
				bloodCtrl.Value.AddBloodMask(_1);
			}
		}
	}

	private void EventOnPreviewSceneActorBlood(int _1, int _1)
	{
		if (m_bloodCtrls.TryGetValue(_1, out var value))
		{
			value.PreviewSceneBloodChange(_1);
		}
	}

	private void EventOnCancelPreviewSceneActorBlood(int _1)
	{
		if (m_bloodCtrls.TryGetValue(_1, out var value))
		{
			value.CancelPreviewSceneActorBlood();
		}
	}

	private void EventOnShowBloodPercentValue(bool _1, int _1, int _1)
	{
		if (m_bloodCtrls.TryGetValue(_1, out var value))
		{
			value.ShowOrHideBloodPercentText(_1, _1);
		}
	}

	private void EventOnRiderShiChange(int _1)
	{
		if (m_bloodCtrls.TryGetValue(_1, out var value))
		{
			value.UpdateShi(_1: true);
		}
	}

	private void EventOnPreviewRiderShi(int _1, int _1)
	{
		if (m_bloodCtrls.TryGetValue(_1, out var value))
		{
			value.PreviewRiderShi(_1);
		}
	}

	private void EventOnResetPreviewRiderShi(int _1)
	{
		if (m_bloodCtrls.TryGetValue(_1, out var value))
		{
			value.ResetPreviewRiderShi();
		}
	}
}
