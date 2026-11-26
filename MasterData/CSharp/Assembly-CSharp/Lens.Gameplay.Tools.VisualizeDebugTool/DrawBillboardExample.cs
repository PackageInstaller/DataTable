using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawBillboardExample : MonoBehaviour
{
	public DebugBillboard m_DebugBillboard;

	private float m_GridSize = 4f;

	private void Start()
	{
		DrawDebugTools.AddBillboardToDrawList(m_DebugBillboard);
	}

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		m_DebugBillboard.Position = transform.position + new Vector3(0f, 1f, 0f);
		DrawDebugTools.DrawString3D(transform.position + new Vector3(0f, 0f, (0f - m_GridSize) / 2f - 0.6f), Quaternion.Euler(90f, 0f, 0f), "BILLBOARD", TextAnchor.MiddleCenter, Color.white, 2f);
	}
}
