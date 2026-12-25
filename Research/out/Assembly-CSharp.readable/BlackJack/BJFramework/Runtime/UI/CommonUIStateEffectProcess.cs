namespace BlackJack.BJFramework.Runtime.UI;

public class CommonUIStateEffectProcess : UIProcess
{
	public UIPlayingEffectInfo UIPlayingEffectInfo { get; private set; }

	public CommonUIStateEffectProcess(UIPlayingEffectInfo p1, ProcessExecMode p2)
		: base(p2)
	{
		UIPlayingEffectInfo = p1;
	}

	protected override void OnStart()
	{
		if (UIPlayingEffectInfo != null)
		{
			StartPlayingEffect();
		}
		else
		{
			OnUIPlayingEffectFinished(p1: true);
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
			UIPlayingEffectInfo.UIStateCtrl.StopStateChanging(p1: true);
		}
		if (m_childList != null)
		{
			m_childList.ForEach((UIProcess p1) =>
			{
				p1.Stop(StopOption.Cancel);
			});
		}
		OnProcessEnd(p1: false);
	}

	protected override void OnChildCancel(UIProcess p1)
	{
		OnCancel();
	}

	private void OnUIPlayingEffectFinished(bool p1)
	{
		OnStop((!p1) ? StopOption.Cancel : StopOption.Complete);
	}

	public void StartPlayingEffect()
	{
		UIPlayingEffectInfo.UIStateCtrl.SetToUIStateExtra(UIPlayingEffectInfo.UIStateName, UIPlayingEffectInfo.IsImmediateComplete, UIPlayingEffectInfo.AllowToRefreshSameState, OnUIPlayingEffectFinished);
	}
}
