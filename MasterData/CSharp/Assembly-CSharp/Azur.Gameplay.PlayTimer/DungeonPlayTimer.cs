using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.ProtoID;

namespace Azur.Gameplay.PlayTimer;

public class DungeonPlayTimer : BasePlayTimer
{
	public bool autoStopWhenChestAcquired { get; private set; }

	public bool sendDungeonStartMsg { get; set; } = true;

	public override void OnReset()
	{
		base.OnReset();
		autoStopWhenChestAcquired = false;
		sendDungeonStartMsg = true;
		CloseUI();
	}

	public override void Init(int id, PlayTimerData initData, VarList initArgs = null)
	{
		base.Init(id, initData, initArgs);
		autoStopWhenChestAcquired = initArgs?.GetBool(0) ?? false;
	}

	private void OpenUI()
	{
		PageCommonDungeonTimerOption pageCommonDungeonTimerOption = ClassManager.Get<PageCommonDungeonTimerOption>();
		if (data.mode == EPlayTimerMode.CountDown)
		{
			DungeonTimerCountdownOption dungeonTimerCountdownOption = ClassManager.Get<DungeonTimerCountdownOption>();
			dungeonTimerCountdownOption.tipKey = data.tipLangKey;
			dungeonTimerCountdownOption.warnTime = data.warnTimeMS;
			dungeonTimerCountdownOption.totalCountdownTime = data.totalTimeMS;
			pageCommonDungeonTimerOption.moduleOption = dungeonTimerCountdownOption;
		}
		else
		{
			DungeonTimerUIOptions moduleOption = ClassManager.Get<DungeonTimerNormalOption>();
			pageCommonDungeonTimerOption.moduleOption = moduleOption;
		}
		Page page = UIManager.GetPage("pageCommonDungeonTimer");
		if (page == null)
		{
			UIManager.Open<PageCommonDungeonTimer>(pageCommonDungeonTimerOption);
		}
		else
		{
			page.SetOptions(pageCommonDungeonTimerOption);
		}
	}

	private void CloseUI()
	{
		BasePlayTimer basePlayTimer = AzurWorld.PlayTimerManager?.GetTimer(EPlayTimerType.MultipleDungeonSettle);
		if (basePlayTimer == null || !basePlayTimer.isStarted)
		{
			UIManager.Close<PageCommonDungeonTimer>();
		}
	}

	protected override void ListenEvents()
	{
		base.ListenEvents();
		UIManager.RegisterEvent(EUIStatus.Opened, OnPageOpened);
		if (autoStopWhenChestAcquired)
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnDungeonEntrustChestAcquire, OnDungeonChestAcquired);
		}
	}

	private void OnPageOpened(EUIStatus status, VarList args)
	{
		if (status != EUIStatus.Opened || args.GetString(0) != "pageCommonDungeonTimer")
		{
			return;
		}
		if (isStarted)
		{
			VarList varList = VarList.Get() < (int)data.mode < data.totalTimeMS < data.warnTimeMS;
			if (!string.IsNullOrEmpty(data.tipLangKey))
			{
				varList = varList < data.tipLangKey;
			}
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerStart, varList);
			DispatchRunningTime();
		}
		else
		{
			VarList varList2 = VarList.Get() < (int)data.mode < lastRuntimeTimeMS;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerStop, varList2);
		}
	}

	protected override void CancelEvents()
	{
		base.CancelEvents();
		UIManager.UnregisterEvent(EUIStatus.Opened, OnPageOpened);
		if (autoStopWhenChestAcquired)
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnDungeonEntrustChestAcquire, OnDungeonChestAcquired);
		}
	}

	private void OnDungeonChestAcquired(EWorldEvent et, VarList args)
	{
		if (et == EWorldEvent.OnDungeonEntrustChestAcquire && autoStopWhenChestAcquired)
		{
			Stop(0L);
		}
	}

	public override void Start(long startTimeMS = 0L)
	{
		OpenUI();
		base.Start(startTimeMS);
	}

	public override void Stop(long runningTimeMS = 0L)
	{
		base.Stop(runningTimeMS);
		CloseUI();
	}

	protected override void DispatchStartUI()
	{
		base.DispatchStartUI();
		VarList varList = VarList.Get() < (int)data.mode < data.totalTimeMS < data.warnTimeMS;
		if (!string.IsNullOrEmpty(data.tipLangKey))
		{
			varList = varList < data.tipLangKey;
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerStart, varList);
		if (sendDungeonStartMsg)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoStartDungeonClientOk);
		}
		DispatchRunningTime();
	}

	private void DispatchRunningTime()
	{
		if (runningTimeMS > 0)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerUpdate, VarList.Get() < runningTimeMS);
		}
	}

	public void GMSetCurCountDownTime(float countDownTimeS)
	{
		if (data.mode == EPlayTimerMode.CountDown)
		{
			data.totalTimeMS = runningTimeMS + (long)(countDownTimeS * 1000f);
			OpenUI();
			DispatchStartUI();
		}
	}
}
