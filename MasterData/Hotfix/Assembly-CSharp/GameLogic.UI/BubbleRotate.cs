using Framework.Helper;
using GameLogic.GameModules.StoryModule;
using UnityEngine;

namespace GameLogic.UI;

public class BubbleRotate : MonoBehaviour
{
	public Transform uiTrans_rotate;

	public Transform uiObj_Rotate;

	public float ui_TransSpeedZ = 3f;

	public bool IsOnlyRotate;

	private void Update()
	{
		uiObj_Rotate.Rotate(new Vector3(0f, 0f, ui_TransSpeedZ));
		if (!IsOnlyRotate)
		{
			Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
			if (mainCamera != null)
			{
				transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward, mainCamera.transform.rotation * Vector3.up);
			}
			bool flag = DramaAgent.HideBubbleCount == 0;
			if (uiTrans_rotate.gameObject.activeSelf != flag)
			{
				uiTrans_rotate.gameObject.SetActive(flag);
			}
		}
	}
}
