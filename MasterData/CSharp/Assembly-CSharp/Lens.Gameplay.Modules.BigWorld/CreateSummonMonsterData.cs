using Gameplay.Modules.BigWorld.Core.Enum;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct CreateSummonMonsterData
{
	public int configID;

	public Vector3 position;

	public Quaternion rotation;

	public int lv;

	public ECampType campType;

	public EPlayerNetworkState networkState;

	public int specialTypeParam;

	public int specialColorParam;

	public int colorfulId;

	public int skillid;

	public long skillTrackId;

	public int elementId;

	public int skillLevel;
}
