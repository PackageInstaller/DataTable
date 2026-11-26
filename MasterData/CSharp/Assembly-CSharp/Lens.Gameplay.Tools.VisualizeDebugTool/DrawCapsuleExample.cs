using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawCapsuleExample : MonoBehaviour
{
	private float m_GridSize = 4f;

	private Vector3 m_Position;

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		m_Position = transform.position + new Vector3(0f, 2f, 0f);
		DrawDebugTools.DrawCapsule(m_Position, 2f, 1f, Quaternion.identity, Color.green);
	}
}
