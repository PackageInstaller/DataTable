using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Args;

public class GuideJumpStateArgs : IFsmArgs
{
	public Vector3 startPos;

	public Vector3 endPos;

	public float landHeight;

	public float gravity;

	public Action callback;

	public Action<EGuideJumpExitReason> resultCallback;

	public ulong uniqueId;

	public void SetData(GuideJumpStateArgs args)
	{
		startPos = args.startPos;
		endPos = args.endPos;
		landHeight = args.landHeight;
		gravity = args.gravity;
		callback = args.callback;
		resultCallback = args.resultCallback;
	}

	public void SetUniqueId(ulong id)
	{
		uniqueId = id;
	}

	public override void OnReset()
	{
		startPos = Vector3.zero;
		endPos = Vector3.zero;
		landHeight = 0f;
		gravity = 0f;
		callback = null;
		resultCallback = null;
		uniqueId = 0uL;
	}
}
