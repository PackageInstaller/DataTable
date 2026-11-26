using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawBoxExample : MonoBehaviour
{
	private float m_GridSize = 4f;

	private Vector3 m_Position;

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		m_Position = transform.position + new Vector3(0f, 2f, 0f);
		DrawDebugTools.DrawBox(m_Position, Quaternion.identity, Vector3.one, Color.green);
	}
}
