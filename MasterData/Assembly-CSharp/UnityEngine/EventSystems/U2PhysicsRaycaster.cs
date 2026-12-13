using System.Collections.Generic;

namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/U2 Physics Raycaster")]
[RequireComponent(typeof(Camera))]
public class U2PhysicsRaycaster : PhysicsRaycaster
{
	private PointerEventData m_tempEventData = new PointerEventData(null);

	public override void Raycast(PointerEventData _1, List<RaycastResult> _1)
	{
		Vector2 position = _1.position;
		position.x = position.x / (float)Screen.width * (float)eventCamera.pixelWidth;
		position.y = position.y / (float)Screen.height * (float)eventCamera.pixelHeight;
		m_tempEventData.position = position;
		base.Raycast(m_tempEventData, _1);
	}
}
