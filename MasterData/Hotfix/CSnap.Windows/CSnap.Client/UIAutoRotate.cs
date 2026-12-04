using UnityEngine;

namespace CSnap.Client;

public class UIAutoRotate : UIComponentBase
{
	public Vector3 EulerAngleSpeed;

	private bool playing;

	public override void OnOpen()
	{
		base.OnOpen();
		playing = true;
		AddUpdate();
	}

	public override void OnClose()
	{
		RemoveUpdate();
		base.OnClose();
		playing = false;
	}

	protected override void OnUpdate()
	{
		if (playing && EulerAngleSpeed != Vector3.zero)
		{
			transform.localRotation = Quaternion.Euler(EulerAngleSpeed * Time.deltaTime) * transform.localRotation;
		}
	}
}
