using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Args;

public class KnockUpStateArgs : IFsmArgs
{
	public Vector3 dir;

	public TKnockBack knockBackConfig;

	public bool useGravity;

	public int id;

	public bool hitIgnoreTimeScale;

	public ulong elementUniqueId;

	public bool isPreRemote;

	public void SetData(KnockUpStateArgs args)
	{
		dir = args.dir;
		knockBackConfig = args.knockBackConfig;
		useGravity = args.useGravity;
		intParam1 = args.intParam1;
		floatParam1 = args.floatParam1;
		id = args.id;
		hitIgnoreTimeScale = args.hitIgnoreTimeScale;
		elementUniqueId = args.elementUniqueId;
		isPreRemote = args.isPreRemote;
	}

	public override void OnReset()
	{
	}
}
