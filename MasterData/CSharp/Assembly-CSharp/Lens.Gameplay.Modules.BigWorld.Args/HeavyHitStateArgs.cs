using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Args;

public class HeavyHitStateArgs : IFsmArgs
{
	public TKnockBack knockBackConfig;

	public float duration;

	public bool hitIgnoreTimeScale;

	public Vector3 dir;

	public ulong elementUniqueId;

	public bool isPreRemote;

	public void SetData(HeavyHitStateArgs args)
	{
		knockBackConfig = args.knockBackConfig;
		duration = args.duration;
		dir = args.dir;
		intParam1 = args.intParam1;
		floatParam1 = args.floatParam1;
		hitIgnoreTimeScale = args.hitIgnoreTimeScale;
		elementUniqueId = args.elementUniqueId;
		isPreRemote = args.isPreRemote;
	}

	public override void OnReset()
	{
	}
}
