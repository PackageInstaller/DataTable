using UnityEngine;

namespace Azur.Gameplay.UI;

public class PagePhotographOption : UIOptions
{
	public Vector3 targetPos;

	public string keyTitle;

	public float cameraRotateSpeed;

	public float cameraMoveSpeed;

	public override void OnReset()
	{
		base.OnReset();
		targetPos = Vector3.zero;
		keyTitle = null;
		cameraRotateSpeed = 0f;
		cameraMoveSpeed = 0f;
	}
}
