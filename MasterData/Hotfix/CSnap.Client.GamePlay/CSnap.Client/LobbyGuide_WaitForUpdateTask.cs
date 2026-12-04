using CSnap.Client.Flows;
using CSnap.Core;
using cfg.client;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_WaitForUpdateTask))]
public class LobbyGuide_WaitForUpdateTask : LobbyGuideStepNodeBase
{
	protected int taskId;

	protected int delayTimeMs = 100;

	private uint _timerId;

	private bool _waitingForDelay;

	protected override void OnDeserialize(GuideNode tbData)
	{
		base.OnDeserialize(tbData);
		taskId = tbData.IntParam1;
		delayTimeMs = tbData.IntParam2;
	}

	protected override void OnAddListeners()
	{
		base.OnAddListeners();
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
	}

	protected override void OnRemoveListeners()
	{
		base.OnRemoveListeners();
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdatTaskSignal);
	}

	protected override void OnReset()
	{
		base.OnReset();
		taskId = 0;
		delayTimeMs = 100;
		_waitingForDelay = false;
		RemoveTimer();
	}

	private void OnUpdatTaskSignal(int value)
	{
		Log($"OnUpdatTaskSignal: {value}, taskId: {taskId}");
		if (!_waitingForDelay && (taskId == 0 || taskId == value))
		{
			if (delayTimeMs > 0)
			{
				RemoveTimer();
				_waitingForDelay = true;
				_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(Success, (float)delayTimeMs / 1000f);
			}
			else
			{
				Success();
			}
		}
	}

	private void Success()
	{
		Log("Success");
		_waitingForDelay = false;
		RemoveTimer();
		DoOutput("Out");
	}

	private void RemoveTimer()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}
}
