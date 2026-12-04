using CSnap.UIFramework;

namespace CSnap.Client;

public abstract class BDCompPanelBase : APanelController
{
	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<BuildDeckIndexPanelRefreshSignal>().AddListener(OnBuildDeckIndexPanelRefreshSignal);
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<BuildDeckIndexPanelRefreshSignal>().AddListener(OnBuildDeckIndexPanelRefreshSignal);
	}

	private void OnBuildDeckIndexPanelRefreshSignal(int arg1, int arg2)
	{
		__RefreshUI(arg1, arg2);
	}

	protected abstract void __RefreshUI(int arg1, int arg2);
}
