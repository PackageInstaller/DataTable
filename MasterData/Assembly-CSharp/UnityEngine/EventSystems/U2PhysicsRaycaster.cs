using System.Collections.Generic;

namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/U2 Physics Raycaster")]
[RequireComponent(typeof(Camera))]
public class U2PhysicsRaycaster : PhysicsRaycaster
{
	private PointerEventData m_tempEventData = new PointerEventData(null);

	public override void Raycast(PointerEventData p1, List<RaycastResult> p2)
	{
		Vector2 position = p1.position;
		position.x = position.x / (float)Screen.width * (float)eventCamera.pixelWidth;
		position.y = position.y / (float)Screen.height * (float)eventCamera.pixelHeight;
		m_tempEventData.position = position;
		base.Raycast(m_tempEventData, p2);
	}
}
