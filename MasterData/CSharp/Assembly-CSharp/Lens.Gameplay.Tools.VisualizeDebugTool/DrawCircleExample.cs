using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawCircleExample : MonoBehaviour
{
	private float m_GridSize = 4f;

	private Vector3 m_Position;

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		m_Position = transform.position + new Vector3(0f, 0.5f, 0f);
		DrawDebugTools.DrawCircle(m_Position, 1f, 12, Color.green);
	}
}
