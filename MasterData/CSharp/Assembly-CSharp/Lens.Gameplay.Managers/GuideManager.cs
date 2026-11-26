using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.VersionCheck;
using Lens.Framework;
using Lens.Gameplay.Managers.Trigger;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Managers;

public class GuideManager : BasePlay
{
	public enum EParamType
	{
		INT = 1
	}

	private AliveEntity m_hero;

	private readonly GuideTriggerManager _guideTriggerManager = new GuideTriggerManager();

	protected override void OnCreate()
	{
		RefreshMainControl();
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
	}

	protected override void OnDispose()
	{
		m_hero?.handler?.animatorStateChangeHandler?.Remove(OnAnimStateChange);
		m_hero = null;
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
	}

	private void OnMainControlSnapshot(EModuleBattleEvents id, VarList args)
	{
		RefreshMainControl();
	}

	private void RefreshMainControl()
	{
		m_hero?.handler?.animatorStateChangeHandler?.Remove(OnAnimStateChange);
		m_hero = null;
		m_hero = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		m_hero?.handler.animatorStateChangeHandler.Add(OnAnimStateChange);
	}

	private void OnAnimStateChange(int layer, StateNotifyType type, string name)
	{
		if (type == StateNotifyType.Enter)
		{
			EventAdapter<EGuideEvents>.instance.Dispatch(EGuideEvents.HeroAnimStateChangedEnter, VarList.Get() < name);
		}
	}

	public void TryTriggerGuideByParams(int guideTypeId, int intParam)
	{
		EventAdapter<EGuideEvents>.instance.Dispatch(EGuideEvents.TriggerGuideByParamsFromCSharp, VarList.Get() < guideTypeId < 1 < intParam);
	}

	public static bool CheckInRealTimePetCatchState()
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance == null || !realTimePetCatchInstance.IsActive)
		{
			return false;
		}
		return true;
	}

	public static bool CheckInShowQuickItemBarState()
	{
		return AzurWorld.QuickItemMgr.isShowQuickItemBar;
	}

	public static void ExitRealTimePetCatchState()
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance != null && realTimePetCatchInstance.IsActive)
		{
			realTimePetCatchInstance.Exit();
		}
	}

	public static void ExitShowQuickItemBarState()
	{
		VarList args = VarList.Get() < value: false;
		AzurWorld.QuickItemMgr?.Dispatch(EQuickItemEvent.QuickItemBarShowOrHide, args);
	}

	public static bool InLineReviewState()
	{
		return VersionCheckHelper.GetGamePackageVersionType() == EVersionType.LineReview;
	}

	public static bool CheckGetEndBookCptNum(int cfgParam)
	{
		return ((AzurWorld.scenarioManager.GlobalData.GetEndBookCptNum(60001) > 0) ? 1 : 0) == cfgParam;
	}

	public static bool CheckEndlessIsOpen(int cfgParam)
	{
		return (AzurWorld.scenarioManager.EndlessTrial.Data.GetEndlessIsOpen(60001) ? 1 : 0) == cfgParam;
	}

	public void RegisterEventListeners()
	{
		_guideTriggerManager.Init();
	}

	public void UnregisterEventListeners()
	{
		_guideTriggerManager.Dispose();
	}

	public List<int> GetRegisteredConditionTypes()
	{
		return new List<int>(_guideTriggerManager.TriggerIds);
	}

	public int TryCheckCondition(int conditionId, object eventParam)
	{
		TDGuideCondition data = TDBaseTable<TDGuideConditionTable, TDGuideCondition, int>.GetData(conditionId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return 0;
		}
		if (!_guideTriggerManager.TryGetTrigger(data.type, out var trigger))
		{
			return 0;
		}
		try
		{
			return (!trigger.Check(eventParam, data.param)) ? 1 : 2;
		}
		catch (Exception ex)
		{
			MJLog.LogError("GuideManager.TryCheckCondition error, conditionId={0}, param={1}: {2}", conditionId, data.param, ex.Message, ELogModule.Guide);
			return 1;
		}
	}

	public static void TryTriggerGuideByParams(GuideTriggerParams triggerParams)
	{
		if (triggerParams != null)
		{
			LuaShitManager.GuideManager.DoAction("tryTriggerGuideByParams", triggerParams.ToLuaTable());
		}
	}

	public static void DispatchGuideParams(params GuideParam[] guideParams)
	{
		TriggerGuideParamEventArgs e = ClassManager.Get<TriggerGuideParamEventArgs>();
		e.guideParams.AddRange(guideParams);
		ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
		ClassManager.Free(e);
	}

	public static void DispatchGuideById(int guideId, Action callBack = null)
	{
		TriggerGuideEventArgs e = ClassManager.Get<TriggerGuideEventArgs>();
		e.guideId = guideId;
		e.callBack = callBack;
		ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
		ClassManager.Free(e);
	}
}
