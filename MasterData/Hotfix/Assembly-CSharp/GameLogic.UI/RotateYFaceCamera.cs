using Framework.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class RotateYFaceCamera : MonoBehaviour
{
	private void Update()
	{
		if (!MonoSingleton<WorldSceneMgr>.Valid())
		{
			return;
		}
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		if (mainCamera != null)
		{
			Vector3 forward = transform.forward;
			Vector3 to = mainCamera.transform.position - transform.position;
			if (Vector3.Angle(forward, to) < 90f)
			{
				transform.Rotate(transform.up, 180f);
			}
		}
	}
}
