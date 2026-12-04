using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导等待任务刷新", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_WaitForUpdateTask : Flow_Guide_Condition_Base
{
	[Header("等待刷新的任务Id, 0为任意任务")]
	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_1, "等待刷新的任务Id, 0为任意任务")]
	public int taskId;

	[Header("触发后的额外等待时间，单位毫秒")]
	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_2, "触发后的额外等待时间，单位毫秒")]
	public int delayTimeMs = 100;

	private uint _timerId;

	private bool _waitingForDelay;

	public override string name => $"等待任务刷新\n <color=#95ff00>任务id: {taskId}\n额外等待{delayTimeMs}ms</color>" + GetJumpPoint();

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdatTaskSignal);
	}

	private void OnUpdatTaskSignal(int value)
	{
		if (_waitingForDelay || (taskId != 0 && taskId != value))
		{
			return;
		}
		if (delayTimeMs > 0)
		{
			if (_timerId != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
				_timerId = 0u;
			}
			_waitingForDelay = true;
			_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(Success, (float)delayTimeMs / 1000f);
		}
		else
		{
			Success();
		}
	}

	private void Success()
	{
		_waitingForDelay = false;
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		OnSuccess();
		ClearMessageListener();
	}
}
