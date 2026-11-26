using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Args;

public class HitStateArgs : IFsmArgs
{
	public int hitType;

	public TKnockBack knockBackConfig;

	public float hitProtectedTime;

	public Vector3 dir;

	public bool hitIgnoreTimeScale;

	public ulong elementUniqueId;

	public bool isPreRemote;

	public void SetData(HitStateArgs args)
	{
		hitType = args.hitType;
		knockBackConfig = args.knockBackConfig;
		hitProtectedTime = args.hitProtectedTime;
		dir = args.dir;
		floatParam1 = args.floatParam1;
		intParam1 = args.intParam1;
		hitIgnoreTimeScale = args.hitIgnoreTimeScale;
		elementUniqueId = args.elementUniqueId;
		isPreRemote = args.isPreRemote;
	}

	public override void OnReset()
	{
		isPreRemote = false;
	}
}
