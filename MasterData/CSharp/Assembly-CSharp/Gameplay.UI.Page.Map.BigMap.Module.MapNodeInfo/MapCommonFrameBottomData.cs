using UnityEngine.Events;

namespace Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;

public sealed class MapCommonFrameBottomData
{
	public MapCommonFrameBottomLayout Layout;

	public string PrimaryText;

	public string PrimaryTextE;

	public string SecondaryText;

	public string SecondaryTextE;

	public UnityAction OnClickPrimary;

	public UnityAction OnClickSecondary;
}
