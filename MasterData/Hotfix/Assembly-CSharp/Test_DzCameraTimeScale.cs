using UnityEngine;

public class Test_DzCameraTimeScale : MonoBehaviour
{
	public float m_ScaleTime = 0.1f;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.LeftShift))
		{
			Time.timeScale = m_ScaleTime;
		}
		if (Input.GetKeyUp(KeyCode.LeftShift))
		{
			Time.timeScale = 1f;
		}
	}
}
