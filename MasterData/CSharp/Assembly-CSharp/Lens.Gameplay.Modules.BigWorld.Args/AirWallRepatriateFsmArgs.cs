using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Args;

public class AirWallRepatriateFsmArgs : IFsmArgs
{
	public Vector3 targetDir;

	public float duration;

	public Action callback;

	public Action failCallback;

	public void SetData(AirWallRepatriateFsmArgs args)
	{
		targetDir = args.targetDir;
		duration = args.duration;
		callback = args.callback;
		failCallback = args.failCallback;
	}

	public override void OnReset()
	{
		targetDir = default;
		duration = 0f;
		callback = null;
		failCallback = null;
		base.OnReset();
	}
}
