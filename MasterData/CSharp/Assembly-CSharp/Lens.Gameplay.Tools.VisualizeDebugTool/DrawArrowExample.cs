using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawArrowExample : MonoBehaviour
{
	private float m_GridSize = 4f;

	private Vector3 m_Position;

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		m_Position = transform.position + new Vector3(0f, 0f, 0f);
		DrawDebugTools.DrawDirectionalArrow(m_Position, m_Position + new Vector3(1f, 3f, 1f), 0.2f, Color.green);
		m_Position = transform.position + new Vector3(0f, 0f, (0f - m_GridSize) / 2f - 0.6f);
		DrawDebugTools.DrawString3D(m_Position, Quaternion.Euler(90f, 0f, 0f), "ARROW", TextAnchor.LowerLeft, Color.white, 2f);
	}
}
