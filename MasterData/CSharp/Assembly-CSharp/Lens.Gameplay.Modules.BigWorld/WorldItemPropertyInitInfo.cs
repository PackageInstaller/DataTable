using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct WorldItemPropertyInitInfo
{
	public EntityHandle owner;

	public Vector3 pos;

	public Quaternion rot;

	public ECampType CampType;

	public string configName;

	public int itemLevel;

	public int blueprintId;
}
