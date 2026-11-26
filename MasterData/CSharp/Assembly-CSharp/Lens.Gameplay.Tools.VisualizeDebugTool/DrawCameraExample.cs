using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawCameraExample : MonoBehaviour
{
	private float m_GridSize = 4f;

	private Vector3 m_Position;

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		DrawDebugTools.DrawCamera(transform.GetChild(0).GetComponent<Camera>(), Color.cyan);
	}
}
