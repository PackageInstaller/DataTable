using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class HitTransmitArgs : BaseTransmitArgs
{
	public TKnockBack knockBackConfig;

	public int hitType;

	public Vector3 direction;

	public int id;

	public bool hitIgnoreTimeScale;

	public Vector3 entityDirection;

	public ulong elementUniqueId;

	public override void OnReset()
	{
		knockBackConfig = null;
		hitType = 0;
		id = 0;
		hitIgnoreTimeScale = false;
	}
}
