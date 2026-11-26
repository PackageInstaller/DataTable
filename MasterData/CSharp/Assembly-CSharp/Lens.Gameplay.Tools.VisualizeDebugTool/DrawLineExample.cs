using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawLineExample : MonoBehaviour
{
	private float m_GridSize = 4f;

	private Vector3 m_Position;

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		m_Position = transform.position + new Vector3(-1.5f, 0.3f, -1.5f);
		DrawDebugTools.DrawLine(m_Position, m_Position + new Vector3(3f, 0f, 3f), Color.green);
	}
}
