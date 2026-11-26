using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawRaycastHitExample : MonoBehaviour
{
	public GameObject m_Sphere_1;

	public GameObject m_Sphere_2;

	public Transform m_RaycastOrigin;

	private Vector3 m_CubeInitialLocation;

	private float m_GridSize = 4f;

	private Vector3 m_Position;

	private float m_MoveSpeed = 1f;

	private float m_MoveLenght = 4f;

	private void Start()
	{
	}

	private void Update()
	{
		Vector3 localPosition = new Vector3(m_Sphere_1.transform.localPosition.x, m_Sphere_1.transform.localPosition.y, Mathf.Sin(Time.timeSinceLevelLoad * m_MoveSpeed) * m_MoveLenght);
		Vector3 localPosition2 = new Vector3(m_Sphere_2.transform.localPosition.x, m_Sphere_1.transform.localPosition.y, Mathf.Cos(Time.timeSinceLevelLoad * m_MoveSpeed * 0.6f) * m_MoveLenght);
		m_Sphere_1.transform.localPosition = localPosition;
		m_Sphere_2.transform.localPosition = localPosition2;
		DrawDebugTools.DrawGrid(transform.position, m_GridSize, 1f, 0f);
		m_Position = transform.position + new Vector3(0f, 0f, 0f);
		Physics.Raycast(m_RaycastOrigin.position, m_RaycastOrigin.forward, out var hitInfo, 10f);
		DrawDebugTools.DrawRaycastHit(m_RaycastOrigin.position, m_RaycastOrigin.forward, 10f, hitInfo);
	}
}
