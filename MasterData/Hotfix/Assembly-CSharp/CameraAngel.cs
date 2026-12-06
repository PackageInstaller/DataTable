using Cinemachine;
using UnityEngine;

public class CameraAngel : MonoBehaviour
{
	public Transform source;

	public Transform target;

	public CinemachineVirtualCamera virtualCamera;

	private float DHGMFPJDFNG;

	public float a = 0.033078633f;

	public float b = -0.0062942556f;

	public float c = 0.00032685132f;

	public float d = -6.40119E-06f;

	public float e;

	public void Update()
	{
		if (!(source == null) && !(target == null))
		{
			Vector3 vector = target.position - source.position;
			float x = Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
			DHGMFPJDFNG = Mathf.Atan2(vector.y, x) * 57.29578f;
			CinemachineTransposer cinemachineComponent = virtualCamera.GetCinemachineComponent<CinemachineTransposer>();
			if (cinemachineComponent != null)
			{
				cinemachineComponent.m_FollowOffset.y = a + b * DHGMFPJDFNG + c * Mathf.Pow(DHGMFPJDFNG, 2f) + d * Mathf.Pow(DHGMFPJDFNG, 3f) + e * Mathf.Pow(DHGMFPJDFNG, 4f);
			}
		}
	}
}
