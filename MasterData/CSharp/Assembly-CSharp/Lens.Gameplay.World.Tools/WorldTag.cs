using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public class WorldTag : MonoBehaviour
{
	public Color color = Color.red;

	private TextMesh m_txtMesh;

	private Vector3 m_direction = new Vector3(0f, 10f, 0f);

	public TextMesh txtMesh
	{
		get
		{
			if (!m_txtMesh)
			{
				Transform transform = base.transform.Find("TextMesh");
				if (!transform)
				{
					transform = new GameObject("TextMesh").transform;
					transform.SetParent(base.transform);
					transform.gameObject.AddComponent<MeshRenderer>();
					m_txtMesh = transform.gameObject.AddComponent<TextMesh>();
				}
				else
				{
					m_txtMesh = transform.gameObject.GetComponent<TextMesh>();
				}
				m_txtMesh.text = name;
				m_txtMesh.characterSize = 5f;
				m_txtMesh.fontStyle = FontStyle.Bold;
				m_txtMesh.anchor = TextAnchor.UpperCenter;
				m_txtMesh.alignment = TextAlignment.Center;
			}
			return m_txtMesh;
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = color;
		Gizmos.DrawCube(size: new Vector3(0.2f, m_direction.y, 0.2f), center: new Vector3(transform.position.x, transform.position.y + m_direction.y / 2f, transform.position.z));
		Gizmos.DrawSphere(transform.position + m_direction, 0.8f);
	}
}
