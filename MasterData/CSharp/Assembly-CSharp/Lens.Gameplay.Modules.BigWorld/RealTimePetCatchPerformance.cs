using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.ScreenGuide;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RealTimePetCatchPerformance : IRealTimePetCatchPerformance
{
	private struct TimerData(int entityId, float elapsedTime = 0f)
	{
		public readonly int entityId = entityId;

		public float elapsedTime = elapsedTime;
	}

	private const string PET_CATCH_CONFIG_PATH = "Config/PetCatch/pet_catch_config.asset";

	private const string PET_CATCH_PAGE_NAME = "pageGetPet";

	private const string PET_CATCH_SCREEN_GUIDE_PAGE_NAME = "pagePetCatchScreenGuide";

	private const float CLOSE_GUIDE_DELAY = 10f;

	private readonly List<PetCatchPerformanceStateBase> m_hitStates = new List<PetCatchPerformanceStateBase>();

	private readonly List<PetCatchPerformanceStateBase> m_resStates = new List<PetCatchPerformanceStateBase>();

	private readonly Dictionary<int, int> m_guideIdMap = new Dictionary<int, int>();

	private readonly List<TimerData> m_hitTimeoutTimers = new List<TimerData>();

	private readonly List<TimerData> m_firstCatchTimers = new List<TimerData>();

	private readonly HashSet<int> m_notify = new HashSet<int>();

	private readonly HashSet<int> m_forceNotifyEntities = new HashSet<int>();

	private readonly HashSet<int> m_firstCatchEntities = new HashSet<int>();

	private int m_openingUIEntityId = -1;

	private bool m_pageOpening;

	private bool m_screenGuidePageOpening;

	private float m_closeGuideTimer;

	private RealTimePetCatchPerformanceArgs m_args;

	private PetCatchManager m_petCatchManager;

	private ScreenGuideManager m_guideManager;

	private int m_updateTimerId;

	public RealTimePetCatchPerformance()
	{
		LoadPetCatchConfig();
	}

	private void LoadPetCatchConfig()
	{
		string address = ZString.Format("Assets/ResourcesAssets/{0}", "Config/PetCatch/pet_catch_config.asset");
		AssetOperation configOp = AssetManager.Instance.LoadAssetSync<PetCatchConfig>(address, EAssetOperationModule.World);
		OnPetCatchConfigLoaded(configOp);
	}

	private void OnPetCatchConfigLoaded(AssetOperation configOp)
	{
		if (!configOp.IsValid)
		{
			MJLog.LogError("PetCatchManager[配置加载]: 没有找到配置文件: {0}", "Config/PetCatch/pet_catch_config.asset", ELogModule.PetCatch);
			return;
		}
		PetCatchConfig asset = configOp.GetAsset<PetCatchConfig>();
		m_args = new RealTimePetCatchPerformanceArgs(asset);
		configOp.Dispose();
		Enter();
	}

	public void Enter()
	{
		if (m_updateTimerId <= 0)
		{
			m_petCatchManager = AzurWorld.PetCatchManagerMgr;
			m_guideManager = AzurWorld.ScreenGuideMgr;
			StartUpdate();
			UIManager.RegisterEvent(EUIStatus.Opened, OnPageOpen);
			UIManager.RegisterEvent(EUIStatus.Closed, OnPageClose);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChanged);
		}
	}

	public void Exit()
	{
		if (m_updateTimerId == 0)
		{
			return;
		}
		StopUpdate();
		foreach (PetCatchPerformanceStateBase hitState in m_hitStates)
		{
			hitState.OnExit(out var ctx);
			ClassManager.Free(hitState);
			ClassManager.Free(ctx);
		}
		foreach (PetCatchPerformanceStateBase resState in m_resStates)
		{
			resState.OnExit(out var ctx2);
			ClassManager.Free(resState);
			ClassManager.Free(ctx2);
		}
		m_hitStates.Clear();
		m_resStates.Clear();
		m_notify.Clear();
		m_forceNotifyEntities.Clear();
		m_firstCatchEntities.Clear();
		m_hitTimeoutTimers.Clear();
		m_firstCatchTimers.Clear();
		RemoveAllScreenGuides();
		m_openingUIEntityId = -1;
		m_screenGuidePageOpening = false;
		m_closeGuideTimer = 0f;
		m_petCatchManager.TriggerPerformanceEvent(-1, EPetCatchPerformanceEventType.PerformEnd);
		UIManager.UnregisterEvent(EUIStatus.Opened, OnPageOpen);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClose);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChanged);
		UIManager.Close("pagePetCatchScreenGuide");
		m_petCatchManager = null;
		m_guideManager = null;
	}

	private void OnMultiPlayerCityChanged(EWorldEvent id, VarList args)
	{
		if (args != null && args.GetBool(0))
		{
			Exit();
		}
	}

	private void StartUpdate()
	{
		StopUpdate();
		m_updateTimerId = TimerMgr.instance.Repeat(Update, 0f);
	}

	private void StopUpdate()
	{
		if (m_updateTimerId != 0)
		{
			TimerMgr.instance.Stop(m_updateTimerId);
			m_updateTimerId = 0;
		}
	}

	private void OnPageOpen(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (text == "pageGetPet")
		{
			m_pageOpening = true;
		}
		else if (text == "pagePetCatchScreenGuide")
		{
			m_screenGuidePageOpening = true;
		}
	}

	private void OnPageClose(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (text == "pageGetPet")
		{
			m_pageOpening = false;
		}
		else if (text == "pagePetCatchScreenGuide")
		{
			m_screenGuidePageOpening = false;
		}
	}

	private void Update(float deltaTime)
	{
		if (!m_pageOpening)
		{
			UpdateHitTimeout(deltaTime);
			UpdateFirstCatchTimeOut(deltaTime);
			UpdateEndState(deltaTime);
			UpdateHitState(deltaTime);
			UpdateCloseGuideTimer(deltaTime);
		}
	}

	private void UpdateHitTimeout(float deltaTime)
	{
		for (int num = m_hitTimeoutTimers.Count - 1; num >= 0; num--)
		{
			TimerData value = m_hitTimeoutTimers.get_Item(num);
			value.elapsedTime -= deltaTime;
			m_hitTimeoutTimers.set_Item(num, value);
			if (value.elapsedTime <= 0f)
			{
				PetCatchStateHit petCatchStateHit = RemoveHitState(value.entityId);
				if (petCatchStateHit != null)
				{
					TransitToFail(petCatchStateHit);
				}
			}
		}
	}

	private void UpdateFirstCatchTimeOut(float deltaTime)
	{
		for (int num = m_firstCatchTimers.Count - 1; num >= 0; num--)
		{
			TimerData value = m_firstCatchTimers.get_Item(num);
			value.elapsedTime -= deltaTime;
			m_firstCatchTimers.set_Item(num, value);
			if (value.elapsedTime <= 0f)
			{
				int entityId = value.entityId;
				PetCatchPerformanceStateBase petCatchPerformanceStateBase = null;
				foreach (PetCatchPerformanceStateBase resState in m_resStates)
				{
					if (resState.monsterEntityId == entityId)
					{
						petCatchPerformanceStateBase = resState;
						break;
					}
				}
				if (petCatchPerformanceStateBase == null)
				{
					m_firstCatchTimers.RemoveAt(num);
				}
				else
				{
					NotifyShowPetCatchResult(entityId, petCatchPerformanceStateBase.ballType);
					m_petCatchManager.TriggerPerformanceEvent(entityId, EPetCatchPerformanceEventType.PerformFirstCatch);
					m_openingUIEntityId = entityId;
					m_firstCatchTimers.RemoveAt(num);
				}
			}
		}
	}

	private void UpdateHitState(float deltaTime)
	{
		for (int num = m_hitStates.Count - 1; num >= 0; num--)
		{
			PetCatchPerformanceStateBase petCatchPerformanceStateBase = m_hitStates.get_Item(num);
			petCatchPerformanceStateBase.Update(deltaTime);
			if (petCatchPerformanceStateBase is PetCatchStateHit { IsPerformComplete: not false } petCatchStateHit)
			{
				if (petCatchStateHit.ServerResult == EServerCatchResult.Success)
				{
					TransitToSuccess(petCatchStateHit);
				}
				else if (petCatchStateHit.ServerResult == EServerCatchResult.Fail)
				{
					TransitToFail(petCatchStateHit);
				}
			}
		}
	}

	private void UpdateEndState(float deltaTime)
	{
		for (int num = m_resStates.Count - 1; num >= 0; num--)
		{
			PetCatchPerformanceStateBase petCatchPerformanceStateBase = m_resStates.get_Item(num);
			petCatchPerformanceStateBase.Update(deltaTime);
			switch (petCatchPerformanceStateBase.performState)
			{
			case EPetCatchPerformState.SuccessNotify:
				if (m_notify.Add(petCatchPerformanceStateBase.monsterEntityId))
				{
					if (!m_firstCatchEntities.Contains(petCatchPerformanceStateBase.monsterEntityId))
					{
						NotifyShowPetCatchResult(petCatchPerformanceStateBase.monsterEntityId, petCatchPerformanceStateBase.ballType);
					}
					m_petCatchManager.TriggerPerformanceEvent(petCatchPerformanceStateBase.monsterEntityId, EPetCatchPerformanceEventType.PerformSuccessNotify);
				}
				break;
			case EPetCatchPerformState.FailNotify:
				if (m_notify.Add(petCatchPerformanceStateBase.monsterEntityId))
				{
					m_petCatchManager.TriggerPerformanceEvent(petCatchPerformanceStateBase.monsterEntityId, EPetCatchPerformanceEventType.PerformFailNotify);
				}
				break;
			case EPetCatchPerformState.End:
				RemoveFirstCatchTimer(petCatchPerformanceStateBase.monsterEntityId);
				FinishPerformanceState(petCatchPerformanceStateBase.monsterEntityId);
				break;
			}
		}
	}

	private void UpdateCloseGuideTimer(float deltaTime)
	{
		if (!m_screenGuidePageOpening)
		{
			return;
		}
		if (m_hitStates.Count > 0 || m_resStates.Count > 0)
		{
			m_closeGuideTimer = 10f;
			return;
		}
		m_closeGuideTimer -= deltaTime;
		if (m_closeGuideTimer <= 0f)
		{
			UIManager.Close("pagePetCatchScreenGuide");
			m_closeGuideTimer = 0f;
		}
	}

	private void OnLocalHit(EntityHandle hitMonster, int ballType)
	{
		int num = hitMonster?.entity?.data?.entityId ?? (-1);
		if (num < 0)
		{
			return;
		}
		if (!m_screenGuidePageOpening)
		{
			UIManager.Open("pagePetCatchScreenGuide");
		}
		m_closeGuideTimer = 10f;
		FinishPerformanceState(num);
		if (!CheckHitState(num))
		{
			PetCatchStateHit petCatchStateHit = ClassManager.Get<PetCatchStateHit>();
			PetCatchStateContext petCatchStateContext = ClassManager.Get<PetCatchStateContext>();
			try
			{
				petCatchStateContext.Init(hitMonster, ballType, m_args);
				petCatchStateHit.OnEnter(petCatchStateContext);
			}
			catch (Exception ex)
			{
				MJLog.LogError("[PetCatch] OnLocalHit init exception: {0}", ex.ToString(), ELogModule.BattleLogic);
				ClassManager.Free(petCatchStateHit);
				ClassManager.Free(petCatchStateContext);
				return;
			}
			m_hitStates.Add(petCatchStateHit);
			m_hitTimeoutTimers.Add(new TimerData(num, m_args.ClientDefaultFailDelay));
		}
	}

	private bool CheckHitState(int entityId)
	{
		foreach (PetCatchPerformanceStateBase hitState in m_hitStates)
		{
			if (hitState.monsterEntityId == entityId)
			{
				return true;
			}
		}
		return false;
	}

	private void OnServerResult(int monsterEntityId, bool success, bool forceNotify = false)
	{
		foreach (PetCatchPerformanceStateBase hitState in m_hitStates)
		{
			if (hitState.monsterEntityId == monsterEntityId)
			{
				hitState.SetServerState(success ? EServerCatchResult.Success : EServerCatchResult.Fail);
				if (success & forceNotify)
				{
					m_forceNotifyEntities.Add(monsterEntityId);
				}
				break;
			}
		}
	}

	private void TransitToSuccess(PetCatchPerformanceStateBase hitState)
	{
		int monsterEntityId = hitState.monsterEntityId;
		bool forceNotify = m_forceNotifyEntities.Remove(monsterEntityId);
		PetCatchStateSuccess petCatchStateSuccess = ClassManager.Get<PetCatchStateSuccess>();
		hitState.OnExit(out var ctx);
		AddScreenGuideHud(monsterEntityId, ctx.hitPoint, success: true, forceNotify, out var hudDuration);
		ctx.hudDuration = hudDuration;
		petCatchStateSuccess.OnEnter(ctx);
		m_resStates.Add(petCatchStateSuccess);
		m_hitStates.Remove(hitState);
		RemoveHitTimer(monsterEntityId);
		ClassManager.Free(hitState);
	}

	private void TransitToFail(PetCatchPerformanceStateBase hitState)
	{
		int monsterEntityId = hitState.monsterEntityId;
		PetCatchStateFail petCatchStateFail = ClassManager.Get<PetCatchStateFail>();
		hitState.OnExit(out var ctx);
		AddScreenGuideHud(monsterEntityId, ctx.hitPoint, success: false, forceNotify: false, out var hudDuration);
		ctx.hudDuration = hudDuration;
		petCatchStateFail.OnEnter(ctx);
		m_resStates.Add(petCatchStateFail);
		m_hitStates.Remove(hitState);
		RemoveHitTimer(monsterEntityId);
		ClassManager.Free(hitState);
	}

	private PetCatchStateHit RemoveHitState(int entityId)
	{
		for (int num = m_hitStates.Count - 1; num >= 0; num--)
		{
			PetCatchPerformanceStateBase petCatchPerformanceStateBase = m_hitStates.get_Item(num);
			if (petCatchPerformanceStateBase.monsterEntityId == entityId && petCatchPerformanceStateBase is PetCatchStateHit result)
			{
				m_hitStates.RemoveAt(num);
				return result;
			}
		}
		return null;
	}

	private void RemoveHitTimer(int entityId)
	{
		for (int num = m_hitTimeoutTimers.Count - 1; num >= 0; num--)
		{
			if (m_hitTimeoutTimers.get_Item(num).entityId == entityId)
			{
				m_hitTimeoutTimers.RemoveAt(num);
				break;
			}
		}
	}

	private void FinishPerformanceState(int entityId)
	{
		for (int num = m_resStates.Count - 1; num >= 0; num--)
		{
			PetCatchPerformanceStateBase petCatchPerformanceStateBase = m_resStates.get_Item(num);
			if (petCatchPerformanceStateBase.monsterEntityId == entityId)
			{
				petCatchPerformanceStateBase.OnExit(out var ctx);
				ClassManager.Free(petCatchPerformanceStateBase);
				ClassManager.Free(ctx);
				RemoveScreenGuide(entityId);
				m_petCatchManager.TriggerPerformanceEvent(entityId, EPetCatchPerformanceEventType.PerformEnd);
				m_resStates.RemoveAt(num);
				m_notify.Remove(entityId);
				m_forceNotifyEntities.Remove(entityId);
				m_firstCatchEntities.Remove(entityId);
				break;
			}
		}
	}

	private void RemoveFirstCatchTimer(int entityId)
	{
		for (int num = m_firstCatchTimers.Count - 1; num >= 0; num--)
		{
			if (m_firstCatchTimers.get_Item(num).entityId == entityId)
			{
				m_firstCatchTimers.RemoveAt(num);
				break;
			}
		}
	}

	private void AddScreenGuideHud(int entityId, Vector3 hitPoint, bool success, bool forceNotify, out float hudDuration)
	{
		int num = CalculateInitActiveLeaves(m_petCatchManager.GetCachedMonsterSuccessRate(entityId));
		hudDuration = CalculateCloverAnimDuration(num, success, out var maxJumpTimes);
		if (success)
		{
			bool flag = false;
			foreach (TimerData firstCatchTimer in m_firstCatchTimers)
			{
				if (firstCatchTimer.entityId == entityId)
				{
					flag = true;
					break;
				}
			}
			if (!flag && (forceNotify || m_petCatchManager.IsFirstGetPetByEntityId(entityId)))
			{
				m_firstCatchEntities.Add(entityId);
				float elapsedTime = CalcCloverDuration(maxJumpTimes, success: true, firstCatch: true);
				m_firstCatchTimers.Add(new TimerData(entityId, elapsedTime));
				TryPreloadGetPetPage();
			}
		}
		ScreenGuideBaseItem screenGuideBaseItem = m_guideManager.AddGuideItem(EScreenGuideLogicType.PetCatchTarget, VarList.Get() < entityId < hitPoint < m_args.HudOffsetY + m_args.ShrinkOffsetY < success < num < maxJumpTimes);
		if (screenGuideBaseItem != null)
		{
			m_guideIdMap.set_Item(entityId, screenGuideBaseItem.ID);
		}
	}

	private void TryPreloadGetPetPage()
	{
		UIManager.PreloadPage("pageGetPet");
		AssetPreloader preloader = UIManager.GetPreloader("pageGetPet");
		preloader?.PreloadGameObject("Program/UIScene/pre_petget_ui.prefab");
		preloader?.PreloadGameObject("Program/UIScene/pre_KiboAddBlack.prefab");
	}

	private void RemoveScreenGuide(int entityId)
	{
		if (m_guideIdMap.TryGetValue(entityId, out var value))
		{
			m_guideManager.RemoveItem(value);
			m_guideIdMap.Remove(entityId);
		}
	}

	private void RemoveAllScreenGuides()
	{
		if (m_guideIdMap.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in m_guideIdMap)
		{
			m_guideManager.RemoveItem(item.Value);
		}
		m_guideIdMap.Clear();
	}

	public void TriggerLocalHit(EntityHandle hitMonster, int ballType = 1)
	{
		if (hitMonster != null && hitMonster.IsValid())
		{
			OnLocalHit(hitMonster, ballType);
		}
	}

	public void TriggerServerSuccess(int entityId, int ballType = 1, bool forceNotify = false)
	{
		OnServerResult(entityId, success: true, forceNotify);
	}

	public void TriggerServerFail(int entityId)
	{
		OnServerResult(entityId, success: false);
	}

	public void OnCloseCatchResultUI()
	{
		if (m_openingUIEntityId != -1)
		{
			int openingUIEntityId = m_openingUIEntityId;
			m_openingUIEntityId = -1;
			FinishPerformanceState(openingUIEntityId);
		}
		AzurWorld.DropItemMgr.TryDropElementDustReward();
	}

	private void NotifyShowPetCatchResult(int entityId, int ballType)
	{
		PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
		m_petCatchManager.TryGetPetGuidByEntityId(entityId, out var guid);
		petCatchNoticeArgs.GUID = guid;
		petCatchNoticeArgs.ballType = ballType;
		ExternalManager.DispatchEvent(EExternalEventType.ShowPetCatchResult, petCatchNoticeArgs);
		ClassManager.Free(petCatchNoticeArgs);
	}

	private static int CalculateInitActiveLeaves(float successRate)
	{
		if (successRate >= 50f)
		{
			if (successRate >= 75f)
			{
				return 3;
			}
			return 2;
		}
		if (successRate >= 25f)
		{
			return 1;
		}
		return 0;
	}

	private float CalculateCloverAnimDuration(int initCount, bool success, out int maxJumpTimes)
	{
		int num = 4;
		maxJumpTimes = num - initCount;
		if (!success)
		{
			maxJumpTimes = UnityEngine.Random.Range(0, num - initCount) + 1;
		}
		return CalcCloverDuration(maxJumpTimes, success, firstCatch: false);
	}

	private float CalcCloverDuration(int maxJumpTimes, bool success, bool firstCatch)
	{
		CloverAnimFixedConfig cloverAnimConfig = m_args.CloverAnimConfig;
		float num = (float)Mathf.Max(maxJumpTimes - 1, 0) * cloverAnimConfig.leavesAnimDelay;
		float num2 = cloverAnimConfig.initDelay + cloverAnimConfig.rotationDelay + num;
		if (firstCatch)
		{
			return num2 + cloverAnimConfig.firstCatchDelay;
		}
		return num2 + (success ? cloverAnimConfig.animEndDelaySuccess : cloverAnimConfig.animEndDelayFail);
	}

	public void RefreshPerformanceConfig()
	{
		LoadPetCatchConfig();
	}
}
