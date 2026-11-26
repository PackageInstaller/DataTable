using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawCoordinatesExample : MonoBehaviour
{
	private float m_GridSize = 4f;

	private Vector3 m_Position;

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		m_Position = transform.position + new Vector3(0f, 0.5f, 0f);
		DrawDebugTools.Draw3DCoordinates(m_Position, Quaternion.identity, 2f);
	}
}
