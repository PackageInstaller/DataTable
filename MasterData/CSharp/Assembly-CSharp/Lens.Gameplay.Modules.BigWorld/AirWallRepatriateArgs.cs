using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AirWallRepatriateArgs : BaseTransmitArgs
{
	public Vector3 targetDir;

	public float duration;

	public Action callback;

	public Action failCallback;

	public override void OnReset()
	{
		targetDir = default;
		duration = 0f;
		callback = null;
		failCallback = null;
		base.OnReset();
	}
}
