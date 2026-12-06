using Framework.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class BillBoardFace : MonoBehaviour
{
	public bool Revert;

	public bool OnlyChangeY;

	private void Update()
	{
		if (!MonoSingleton<WorldSceneMgr>.Valid())
		{
			return;
		}
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		if (mainCamera != null)
		{
			Vector3 vector = Vector3.forward;
			if (Revert)
			{
				vector = Vector3.back;
			}
			Vector3 localEulerAngles = transform.localEulerAngles;
			transform.LookAt(transform.position + mainCamera.transform.rotation * vector, mainCamera.transform.rotation * Vector3.up);
			if (OnlyChangeY)
			{
				transform.localEulerAngles = new Vector3(localEulerAngles.x, transform.localEulerAngles.y, localEulerAngles.z);
			}
		}
	}
}
