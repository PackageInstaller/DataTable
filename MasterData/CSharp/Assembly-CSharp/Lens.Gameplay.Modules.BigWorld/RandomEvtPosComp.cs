using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RandomEvtPosComp : MonoBehaviour
{
	public Color color = Color.green;

	private Vector3 m_direction = new Vector3(0f, 10f, 0f);

	public float raidus = 0.3f;

	protected void OnDrawGizmos()
	{
		Gizmos.color = color;
		Gizmos.DrawCube(size: new Vector3(0.2f, m_direction.y, 0.2f), center: new Vector3(transform.position.x, transform.position.y + m_direction.y / 2f, transform.position.z));
		Gizmos.DrawSphere(transform.position, raidus);
		Gizmos.DrawSphere(transform.position + m_direction, raidus);
	}
}
