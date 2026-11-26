namespace Lens.Gameplay.UI;

public class MapGuideExploreNodeItem : MapGuideNodeItem
{
	protected override void DisposeArrivedNodeTarget()
	{
		StoreManager.GetStore<MapStore>().DisposeExploreNodeTargetByNode(nodeTargetInfo.nodeType, nodeTargetInfo.id);
	}
}
