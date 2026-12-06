using Framework.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class BubbleScale : MonoBehaviour
{
	public Transform uiTrans_rotate;

	public Transform uiObj_Scale;

	public float _MaxScale = 1.2f;

	public float _SpeedScale = 101f;

	private void Update()
	{
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		if (mainCamera != null)
		{
			transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward, mainCamera.transform.rotation * Vector3.up);
		}
	}
}
