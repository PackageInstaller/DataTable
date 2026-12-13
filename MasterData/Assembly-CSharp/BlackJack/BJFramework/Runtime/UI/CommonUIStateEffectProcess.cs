namespace BlackJack.BJFramework.Runtime.UI;

public class CommonUIStateEffectProcess : UIProcess
{
	public UIPlayingEffectInfo UIPlayingEffectInfo { get; private set; }

	public CommonUIStateEffectProcess(UIPlayingEffectInfo _1, ProcessExecMode _1)
		: base(_1)
	{
		UIPlayingEffectInfo = _1;
	}

	protected override void OnStart()
	{
		if (UIPlayingEffectInfo != null)
		{
			StartPlayingEffect();
		}
		else
		{
			OnUIPlayingEffectFinished(_1: true);
		}
		base.OnStart();
	}

	protected override void OnCancel()
	{
		if (m_state == UIProcessState.Canceled)
		{
			return;
		}
		m_state = UIProcessState.Canceled;
		if (UIPlayingEffectInfo != null)
		{
			UIPlayingEffectInfo.UIStateCtrl.StopStateChanging(true, true);
		}
		if (m_childList != null)
		{
			m_childList.ForEach((UIProcess uIProcess) =>
			{
				uIProcess.Stop(StopOption.Cancel);
			});
		}
		OnProcessEnd(_1: false);
	}

	protected override void OnChildCancel(UIProcess _1)
	{
		OnCancel();
	}

	private void OnUIPlayingEffectFinished(bool _1)
	{
		OnStop((!_1) ? StopOption.Cancel : StopOption.Complete);
	}

	public void StartPlayingEffect()
	{
		UIPlayingEffectInfo.UIStateCtrl.SetToUIStateExtra(UIPlayingEffectInfo.UIStateName, UIPlayingEffectInfo.IsImmediateComplete, UIPlayingEffectInfo.AllowToRefreshSameState, OnUIPlayingEffectFinished);
	}
}
