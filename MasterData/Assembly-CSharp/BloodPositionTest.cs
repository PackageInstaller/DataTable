using UnityEngine;

public class BloodPositionTest : MonoBehaviour
{
	public Vector3 m_viewPort;

	public Transform m_actor;

	public Transform m_blood;

	public Camera m_mainCamera;

	public Camera m_uiCamera;

	public void Update()
	{
		m_viewPort = m_mainCamera.WorldToViewportPoint(m_actor.position);
		m_viewPort.z = m_blood.GetComponentInParent<Canvas>().GetComponent<RectTransform>().anchoredPosition3D.z;
		Vector3 vector = m_uiCamera.ViewportToWorldPoint(m_viewPort);
		if (Vector3.SqrMagnitude(m_blood.position - vector) > 1E-05f)
		{
			m_blood.position = vector;
			m_blood.localScale = Vector3.one;
		}
	}
}
