using UnityEngine;

namespace CSnap.Client;

public class MiniMapHandler : AbstractMapHandler
{
	protected override eMapControllerId GetMapId()
	{
		return eMapControllerId.Bigmap;
	}

	public MiniMapHandler(MapStyle style)
		: base(style)
	{
		RadarSize = new Vector2(1024f, 1024f);
	}

	public override void SetParent(AbstracBlipObject element)
	{
		base.SetParent(element);
		Vector3 localScale = transelementContainer.transform.localScale;
		element.transform.localScale = new Vector3(1f / localScale.x, 1f / localScale.y, 1f);
		transmask.GetComponent<UISoftMask>().UpdateChildrenMaskable(element.GetComponentsInChildren<Transform>(includeInactive: true));
	}
}
