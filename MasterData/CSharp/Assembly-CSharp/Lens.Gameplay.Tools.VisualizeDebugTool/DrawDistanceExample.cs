using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawDistanceExample : MonoBehaviour
{
	private float m_GridSize = 4f;

	private Vector3 m_Position;

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		m_Position = transform.position + new Vector3((0f - m_GridSize) / 2f, 1f, 0f);
		DrawDebugTools.DrawDistance(m_Position, m_Position + new Vector3(m_GridSize, 0f, 0f), Color.green);
	}
}
