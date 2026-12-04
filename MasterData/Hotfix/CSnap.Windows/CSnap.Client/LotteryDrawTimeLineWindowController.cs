using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class LotteryDrawTimeLineWindowController : AWindowController
{
	private MonoLotteryDrawTimeLineWindowController monoData;

	private uint _timerId;

	private int _robustnessTime = 10;

	private bool _isMainReward;

	protected override void OnOpen()
	{
		RoleDetailsGoController.Instance.ClearAll();
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.LotteryGift);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		if (Data != null)
		{
			LotteryDrawTimeLineParamData lotteryDrawTimeLineParamData = Data as LotteryDrawTimeLineParamData;
			_isMainReward = lotteryDrawTimeLineParamData.isMainReward;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeLineEnd, _robustnessTime);
		if (_isMainReward)
		{
			MonoSingleton<TimelineManager>.Instance.GetDirectorData("GachaActivity_Gold", bBindAsset: false, OnTimeLineEnd);
		}
		else
		{
			MonoSingleton<TimelineManager>.Instance.GetDirectorData("GachaActivity_White", bBindAsset: false, OnTimeLineEnd);
		}
	}

	protected override void OnClose()
	{
	}

	private void OnTimeLineEnd()
	{
		if (_timerId != 0)
		{
			CloseUI();
			ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false);
			if (_timerId != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
				_timerId = 0u;
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryDrawTimeLineWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
