using CSnap.Core;
using LogicTimeLineTools;
using cfg.client;

namespace CSnap.Client;

public class NavigateSeason : NavigateScreen
{
	public override bool DoNavigate(Navigate tbNavigate)
	{
		if (!tbNavigate.SParam1.IsEmpty())
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen(tbNavigate.SParam1);
		}
		return true;
	}
}
