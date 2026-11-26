using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawCylinderExample : MonoBehaviour
{
	private float m_GridSize = 4f;

	private Vector3 m_Position;

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		m_Position = transform.position + new Vector3(0f, 0f, 0f);
		DrawDebugTools.DrawCylinder(m_Position, m_Position + new Vector3(0f, 2f, 0f), 1f, 12, Color.green);
	}
}
