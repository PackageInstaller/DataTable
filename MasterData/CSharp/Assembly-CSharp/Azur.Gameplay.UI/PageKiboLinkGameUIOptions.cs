using System;
using Azur.Gameplay.Graph.Blueprint;

namespace Azur.Gameplay.UI;

public class PageKiboLinkGameUIOptions : UIOptions
{
	public KiboLinkMiniGameConfig gameConfig;

	public string autoRefreshWordsKey;

	public Action<bool, float> gameResultAction;

	public Action pageClosedAction;

	public override void OnReset()
	{
		base.OnReset();
		gameConfig = null;
		autoRefreshWordsKey = null;
		gameResultAction = null;
		pageClosedAction = null;
	}
}
