using Azur.Gameplay.PlayerModule;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class HeroSwitchTransmitArgs : BaseTransmitArgs
{
	public ulong uuid;

	public Vector3 position;

	public float angle;

	public int type;

	public bool isEnter;

	public ESwitchSource switchSource;
}
