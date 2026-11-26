using System;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable;

public struct PlayableGuardTargetInitData
{
	public string playableUnitName;

	public string guardTargetTag;

	public string dummyGuardTargetTag;

	public bool playDummyTargetRepairAnim;

	public string guardTargetAnimState;

	public float guardTime;

	public bool hideDummyEntity;

	public Action<EntityHandle> onGuardTargetInstanceCreated;

	public Action onGuardTargetDying;
}
