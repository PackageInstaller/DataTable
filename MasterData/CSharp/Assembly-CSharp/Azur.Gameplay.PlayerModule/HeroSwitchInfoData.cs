using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class HeroSwitchInfoData : IClass
{
	public ulong lastUUID;

	public ulong nextUUID;

	public Vector3 position;

	public float angle;

	public int switchType;

	public bool isValid;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		lastUUID = 0uL;
		nextUUID = 0uL;
		position = default;
		angle = 0f;
		switchType = 0;
		isValid = false;
	}
}
