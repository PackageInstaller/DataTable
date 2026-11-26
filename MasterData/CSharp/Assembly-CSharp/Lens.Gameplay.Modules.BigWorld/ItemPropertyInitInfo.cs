using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct ItemPropertyInitInfo
{
	public EntityHandle owner;

	public Vector3 pos;

	public Quaternion rot;

	public int configID;

	public ECampType CampType;

	public string configName;

	public int itemLevel;

	public int skillLevel;
}
