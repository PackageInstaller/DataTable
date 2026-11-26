using Azur.Gameplay.UI;
using Lens.Gameplay.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module.Collection;

public sealed class PageMapCollectionOptions : UIOptions
{
	public int sceneId;

	public PageBigMap parentCs;

	public int jumpTabId;

	public int jumpTarget;

	public override void OnReset()
	{
		base.OnReset();
		sceneId = 0;
		parentCs = null;
		jumpTabId = 0;
		jumpTarget = 0;
	}
}
