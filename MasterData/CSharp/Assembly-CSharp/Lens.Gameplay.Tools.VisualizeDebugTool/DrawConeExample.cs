using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawConeExample : MonoBehaviour
{
	private float m_GridSize = 4f;

	private Vector3 m_Position;

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		m_Position = transform.position + new Vector3(0f, 0.3f, -1f);
		DrawDebugTools.DrawCone(m_Position, Vector3.forward, 3f, 30f, 30f, 12, Color.green);
	}
}
