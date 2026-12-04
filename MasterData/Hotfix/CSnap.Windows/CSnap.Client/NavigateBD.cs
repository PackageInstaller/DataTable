using CSnap.Core;
using Model;
using cfg.client;

namespace CSnap.Client;

public class NavigateBD : NavigateScreen
{
	public override bool DoNavigate(Navigate tbNavigate)
	{
		return DoCustomNavigate(tbNavigate.IParam1, tbNavigate.IParam2);
	}

	public override bool DoCustomNavigate(int param1, int param2)
	{
		switch (param1)
		{
		case -1:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BDEntryWindowController");
			return true;
		case 0:
		case 1:
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BuildDeckIndexWindowController"))
			{
				Signals.Get<BuildDeckIndexRefreshSignal>().Dispatch(param1, param2);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("BuildDeckIndexWindowController", new OpenBDCompData(param1, param2));
			}
			return true;
		default:
			return false;
		}
	}
}
