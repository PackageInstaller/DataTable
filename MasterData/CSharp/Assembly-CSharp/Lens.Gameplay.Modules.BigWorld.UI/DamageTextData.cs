using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public struct DamageTextData
{
	public EDamageTextType type;

	public int value;

	public Vector3 hitPoint;

	public int receiverEntityId;

	public DamageRecord record;

	public DamageTextAnimationRuntimeBakedConfig animationRuntimeBakedConfig;

	public int priority;

	public IDamageTextColor damageTextColor;

	public ElementEffectType elementEffectType;

	public EDamageElementalType damageElementalType;

	public float restraintValue;

	public bool isRuntime;

	public EDamageSourceType damageSourceType;
}
