using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawMultipleShapesExample : MonoBehaviour
{
	private float m_GridSize = 6f;

	private Vector3 m_Position;

	private float m_Time;

	private float m_DrawSphereGhostTime = 0.2f;

	private float m_DrawSphereTrailTimeCounter;

	private Vector3 m_DrawSphereTrailLastPos;

	private void Update()
	{
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		DrawDebugTools.DrawBox(transform.position + new Vector3(0f, m_GridSize / 4f, 0f), Quaternion.identity, new Vector3(m_GridSize, m_GridSize / 2f, m_GridSize), Color.cyan);
		m_Time += Time.deltaTime;
		m_Position = transform.position + new Vector3(Mathf.Sin(m_Time) * 2f, 2f + Mathf.Sin(m_Time * 3f), Mathf.Cos(m_Time) * 2f);
		DrawDebugTools.DrawSphere(m_Position, 0.4f, 4, Color.green);
		m_DrawSphereTrailTimeCounter += Time.deltaTime;
		if (m_DrawSphereTrailTimeCounter > m_DrawSphereGhostTime)
		{
			DrawDebugTools.DrawSphere(m_Position, 0.2f, 4, Color.yellow, 1f);
			DrawDebugTools.DrawLine(m_Position, m_DrawSphereTrailLastPos, Color.red, 1f);
			m_DrawSphereTrailTimeCounter = 0f;
			m_DrawSphereTrailLastPos = m_Position;
		}
		DrawDebugTools.DrawDirectionalArrow(transform.position, m_Position, 0.1f, Color.magenta);
		DrawDebugTools.DrawDirectionalArrow(transform.position, Vector3.ProjectOnPlane(m_Position, Vector3.up), 0.1f, Color.magenta);
		DrawDebugTools.DrawDistance(m_Position, Vector3.ProjectOnPlane(m_Position, Vector3.up), Color.blue);
		DrawDebugTools.DrawFloatGraph("Sin Value", Mathf.Sin(m_Time * 3f));
		DrawDebugTools.DrawFloatGraph("Time Since Start", Time.timeSinceLevelLoad);
		DrawDebugTools.Log("Delta time = " + Time.deltaTime, Color.white);
	}
}
