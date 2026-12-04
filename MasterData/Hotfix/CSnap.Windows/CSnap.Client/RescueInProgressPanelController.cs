using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using Entitas;
using Main.Client;
using UnityEngine;

namespace CSnap.Client;

public class RescueInProgressPanelController : APanelController
{
	private MonoRescueInProgressPanelController monoData;

	private uint mCachedEntityId;

	private float mStartTime;

	private float mTotalTime;

	private float mTotalTimeFix;

	protected override void OnOpen()
	{
		base.OnOpen();
		AddUpdate();
		Signals.Get<InteractRescueTimeSignal>().AddListener(OnRescueTimeChange);
	}

	protected override void OnClose()
	{
		mCachedEntityId = 0u;
		mStartTime = 0f;
		mTotalTime = 0f;
		mTotalTimeFix = 0f;
		Signals.Get<InteractRescueTimeSignal>().RemoveListener(OnRescueTimeChange);
		RemoveUpdate();
		base.OnClose();
	}

	private void OnRescueTimeChange(InteractRescueTimeData data)
	{
		if ((mCachedEntityId == 0 || data.ownerEntityId == mCachedEntityId) && !Mathf.Approximately(data.totalTime, 0f))
		{
			mCachedEntityId = data.ownerEntityId;
			mStartTime = data.startTime;
			mTotalTime = data.totalTime;
			mTotalTimeFix = data.speed / mTotalTime;
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3 || mCachedEntityId == 0)
		{
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		Entity entity = world.GetEntity(mCachedEntityId);
		if (entity == null)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("RescueInProgressPanelController");
			return;
		}
		float num = world.CommandFrameTime - mStartTime;
		monoData.sliderTime.value = num * mTotalTimeFix;
		float num2 = mTotalTime - num;
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		if (num2 > 1f)
		{
			monoData.txtTime.SetText(IntToStringCache.ToStringCached((int)num2));
		}
		else
		{
			monoData.txtTime.SetText((math.floor(num2 * 10f) * 0.1f).ToString());
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRescueInProgressPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
