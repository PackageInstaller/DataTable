using BlackJack.ProjectU.Scene;
using UnityEngine;

public class CameraShakeTest : MonoBehaviour
{
	[Header("持续时间")]
	public float m_duration = 0.35f;

	[Header("振幅")]
	public float m_amplitude = 1f;

	[Header("频率")]
	public float m_frequency = 2f;

	protected void Update()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			VirtualCameraShake.Shake(m_duration, m_amplitude, m_frequency);
		}
	}
}
