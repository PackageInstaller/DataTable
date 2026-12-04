using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public static class HitTypeMask
{
	private static readonly Dictionary<string, EFireColliderHardness> tagToHardness = new Dictionary<string, EFireColliderHardness>
	{
		{
			"FireCollider/Normal",
			EFireColliderHardness.Normal
		},
		{
			"FireCollider/Weak",
			EFireColliderHardness.Weak
		},
		{
			"FireCollider/Hard",
			EFireColliderHardness.Hard
		},
		{
			"FireCollider/Additive",
			EFireColliderHardness.Additive
		},
		{
			"FireCollider/LeftArm",
			EFireColliderHardness.LeftArm
		},
		{
			"FireCollider/RightArm",
			EFireColliderHardness.RightArm
		},
		{
			"FireCollider/LeftLeg",
			EFireColliderHardness.LeftLeg
		},
		{
			"FireCollider/RightLeg",
			EFireColliderHardness.RightLeg
		},
		{
			"FireCollider/Extra",
			EFireColliderHardness.Extra
		},
		{
			"FireCollider/NormalPart",
			EFireColliderHardness.NormalPart
		},
		{
			"FireCollider/Minor",
			EFireColliderHardness.Normal
		},
		{
			"FireCollider/Head",
			EFireColliderHardness.Head
		}
	};

	private static readonly Dictionary<EFireColliderHardness, BodyPartStruct> _hurtRateMap = new Dictionary<EFireColliderHardness, BodyPartStruct>
	{
		{
			EFireColliderHardness.Normal,
			new BodyPartStruct(EPropertyEnum.FireColliderNormalHurtRate, EPropertyEnum.Health, EPropertyEnum.MaxHealth)
		},
		{
			EFireColliderHardness.Weak,
			new BodyPartStruct(EPropertyEnum.FireColliderWeakHurtRate, EPropertyEnum.Health, EPropertyEnum.MaxHealth)
		},
		{
			EFireColliderHardness.Hard,
			new BodyPartStruct(EPropertyEnum.FireColliderHardHurtRate, EPropertyEnum.Health, EPropertyEnum.MaxHealth)
		},
		{
			EFireColliderHardness.Additive,
			new BodyPartStruct(EPropertyEnum.FireColliderAdditiveHurtRate, EPropertyEnum.Health, EPropertyEnum.MaxHealth)
		},
		{
			EFireColliderHardness.LeftArm,
			new BodyPartStruct(EPropertyEnum.FireColliderLeftArmHurtRate, EPropertyEnum.LeftArmHealth, EPropertyEnum.LeftArmMaxHealth)
		},
		{
			EFireColliderHardness.RightArm,
			new BodyPartStruct(EPropertyEnum.FireColliderRightArmHurtRate, EPropertyEnum.RightArmHealth, EPropertyEnum.RightArmMaxHealth)
		},
		{
			EFireColliderHardness.LeftLeg,
			new BodyPartStruct(EPropertyEnum.FireColliderLeftLegHurtRate, EPropertyEnum.LeftLegHealth, EPropertyEnum.LeftLegMaxHealth)
		},
		{
			EFireColliderHardness.RightLeg,
			new BodyPartStruct(EPropertyEnum.FireColliderRightLegHurtRate, EPropertyEnum.RightLegHealth, EPropertyEnum.RightLegMaxHealth)
		},
		{
			EFireColliderHardness.Extra,
			new BodyPartStruct(EPropertyEnum.FireColliderExtraHurtRate, EPropertyEnum.ExtraHealth, EPropertyEnum.ExtraMaxHealth)
		},
		{
			EFireColliderHardness.Armor,
			new BodyPartStruct(EPropertyEnum.FireColliderNormalHurtRate, EPropertyEnum.Health, EPropertyEnum.MaxHealth)
		},
		{
			EFireColliderHardness.Head,
			new BodyPartStruct(EPropertyEnum.FireColliderHeadHurtRate, EPropertyEnum.HeadHealth, EPropertyEnum.HeadMaxHealth)
		}
	};

	public static readonly EFireColliderHardness[] SpecificParts = new EFireColliderHardness[7]
	{
		EFireColliderHardness.LeftArm,
		EFireColliderHardness.RightArm,
		EFireColliderHardness.LeftLeg,
		EFireColliderHardness.RightLeg,
		EFireColliderHardness.Extra,
		EFireColliderHardness.Head,
		EFireColliderHardness.NormalPart
	};

	public static int GetSpecificPartsDamageType(BodyPartConfig BodyPartConfig, int hitTypeMask)
	{
		if (BodyPartConfig.FireColliderDamageType.Count <= 0)
		{
			return hitTypeMask;
		}
		EFireColliderHardness eFireColliderHardness = EFireColliderHardness.None;
		EFireColliderHardness[] specificParts = SpecificParts;
		foreach (EFireColliderHardness eFireColliderHardness2 in specificParts)
		{
			if (((uint)hitTypeMask & (uint)eFireColliderHardness2) != 0)
			{
				eFireColliderHardness = eFireColliderHardness2;
			}
		}
		if (eFireColliderHardness != EFireColliderHardness.None)
		{
			int key = (int)math.log2((float)eFireColliderHardness);
			if (BodyPartConfig.FireColliderDamageType.TryGetValue(key, out var value))
			{
				switch ((EFireColliderDamageType)value)
				{
				case EFireColliderDamageType.Weak:
					hitTypeMask |= 2;
					break;
				case EFireColliderDamageType.Hard:
					hitTypeMask |= 4;
					break;
				}
			}
		}
		return hitTypeMask;
	}

	public static EFireColliderHardness HasAnyBodyPart(int hitTypeMask)
	{
		EFireColliderHardness[] specificParts = SpecificParts;
		foreach (EFireColliderHardness eFireColliderHardness in specificParts)
		{
			if (((uint)hitTypeMask & (uint)eFireColliderHardness) != 0)
			{
				return eFireColliderHardness;
			}
		}
		return EFireColliderHardness.None;
	}

	public static int Tag2HitMask(string tag)
	{
		if (!tagToHardness.TryGetValue(tag, out var value))
		{
			return 1;
		}
		return (int)value;
	}

	public static bool HitMaskHasEnum(int hitMask, EFireColliderHardness fireColliderHardness)
	{
		return (int)((uint)hitMask & (uint)fireColliderHardness) > 0;
	}

	public static int GetTagFireColliderEffectIndex(int hitTypeMask)
	{
		if ((hitTypeMask & 2) != 0)
		{
			return 1;
		}
		if ((hitTypeMask & 4) != 0)
		{
			return 2;
		}
		if ((hitTypeMask & 8) != 0)
		{
			return 4;
		}
		if ((hitTypeMask & 0x10) != 0)
		{
			return 5;
		}
		return 0;
	}

	public static EPropertyEnum GetFireColliderHurtRateEnumByHitTypeMask(World _world, int hitTypeMask, int HitBodyPartID = 0)
	{
		if (HitBodyPartID > 0 && (hitTypeMask & 0x400) != 0)
		{
			BodyPartData bodyPartConfig = GameConfigManager.GetIConfigData<BodyPartTableInterface>(_world).GetBodyPartConfig(HitBodyPartID);
			if (bodyPartConfig != null)
			{
				return (EPropertyEnum)(7050 + bodyPartConfig.OffsetNum);
			}
			return EPropertyEnum.FireColliderNormalHurtRate;
		}
		foreach (KeyValuePair<EFireColliderHardness, BodyPartStruct> item in _hurtRateMap)
		{
			if (((uint)hitTypeMask & (uint)item.Key) != 0)
			{
				return item.Value.HurtRateProperty;
			}
		}
		return EPropertyEnum.FireColliderNormalHurtRate;
	}

	public static void ResolveDamageRatePropertyForHit(World world, uint damageEntityId, int hitTypeMask, out EPropertyEnum hurtRate, out int hardness)
	{
		hardness = hitTypeMask;
		if (IsExtraModeAvailable(world, damageEntityId))
		{
			if ((hitTypeMask & 0x100) != 0)
			{
				hurtRate = EPropertyEnum.FireColliderExtraHurtRate;
				return;
			}
			hardness = 1;
			hurtRate = EPropertyEnum.FireColliderNormalHurtRate;
		}
		else
		{
			hurtRate = GetFireColliderHurtRateEnumByHitTypeMask(world, hitTypeMask);
		}
	}

	public static bool IsExtraModeAvailable(World world, uint damageEntityId)
	{
		Entity entity = world.GetEntity(damageEntityId);
		if (entity == null)
		{
			return false;
		}
		PropertyComponent component = entity.GetComponent<PropertyComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (component.PropertyDictionary.ContainsKey(EPropertyEnum.ExtraHealth) && GamePlayStaticUtils.GetFinalPropertyValue(world, damageEntityId, EPropertyEnum.ExtraHealth) > 0f)
		{
			return true;
		}
		return false;
	}

	public static EPropertyEnum GetFireColliderHealthEnumByHitTypeMask(int hitTypeMask)
	{
		foreach (KeyValuePair<EFireColliderHardness, BodyPartStruct> item in _hurtRateMap)
		{
			if (((uint)hitTypeMask & (uint)item.Key) != 0)
			{
				return item.Value.HealthProperty;
			}
		}
		return EPropertyEnum.Health;
	}

	public static EPropertyEnum GetFireColliderHealthEnum(EFireColliderHardness hardness)
	{
		if (_hurtRateMap.TryGetValue(hardness, out var value))
		{
			return value.HealthProperty;
		}
		return EPropertyEnum.Health;
	}

	public static bool TryGetBodyPartStruct(EFireColliderHardness hardness, out BodyPartStruct bodyPartStruct)
	{
		return _hurtRateMap.TryGetValue(hardness, out bodyPartStruct);
	}
}
