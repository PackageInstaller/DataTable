using UnityEngine;

public class CameraTrackHelper : MonoBehaviour
{
	private Vector3 m_helpPoint;

	protected void Update()
	{
		Debug.DrawLine(m_helpPoint, Camera.main.transform.position, Color.green, 20f);
		m_helpPoint = Camera.main.transform.position;
	}
}
