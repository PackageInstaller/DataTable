using System.Collections.Generic;
using Azur.Gameplay.World.Object;

namespace Lens.Gameplay.Modules.Azur;

public class BreakablePropertyDefine
{
	public static readonly Dictionary<string, EPropertyValueType> propertyDic = new Dictionary<string, EPropertyValueType>
	{
		{
			"speed",
			EPropertyValueType.Float
		},
		{
			"duration",
			EPropertyValueType.Float
		},
		{
			"amount",
			EPropertyValueType.Float
		},
		{
			"useBlink",
			EPropertyValueType.Float
		},
		{
			"blinkColor",
			EPropertyValueType.String
		},
		{
			"blinkRange",
			EPropertyValueType.Float
		},
		{
			"MediaPack",
			EPropertyValueType.String
		},
		{
			"MediaPack_Attack",
			EPropertyValueType.String
		},
		{
			"MediaPack_offset",
			EPropertyValueType.Float
		},
		{
			"MediaPack_scale",
			EPropertyValueType.Float
		},
		{
			"Gravity",
			EPropertyValueType.Float
		},
		{
			"Shrink",
			EPropertyValueType.Float
		},
		{
			"YForceSpeed",
			EPropertyValueType.Float
		},
		{
			"MessChaos",
			EPropertyValueType.Float
		},
		{
			"ForceMin",
			EPropertyValueType.Float
		},
		{
			"ForceMax",
			EPropertyValueType.Float
		},
		{
			"RForceMin",
			EPropertyValueType.Float
		},
		{
			"RForceMax",
			EPropertyValueType.Float
		},
		{
			"allStep",
			EPropertyValueType.Float
		},
		{
			"AllBloodList",
			EPropertyValueType.String
		},
		{
			"AllWeaponDamage",
			EPropertyValueType.String
		},
		{
			"DisWeapon",
			EPropertyValueType.String
		},
		{
			"AdvWeapon",
			EPropertyValueType.String
		},
		{
			"canAttackCD",
			EPropertyValueType.Float
		},
		{
			"EffectLoopName",
			EPropertyValueType.String
		},
		{
			"EffectHitName",
			EPropertyValueType.String
		}
	};

	public const string speed = "speed";

	public const string duration = "duration";

	public const string amount = "amount";

	public const string useBlink = "useBlink";

	public const string blinkColor = "blinkColor";

	public const string blinkRange = "blinkRange";

	public const string mediaPack = "MediaPack";

	public const string mediaPackAttack = "MediaPack_Attack";

	public const string mediaPackStage = "MediaPack_Stage";

	public const string mediaPackOffset = "MediaPack_offset";

	public const string mediaPackScale = "MediaPack_scale";

	public const string gravity = "Gravity";

	public const string shrink = "Shrink";

	public const string yForceSpeed = "YForceSpeed";

	public const string messChaos = "MessChaos";

	public const string forceMin = "ForceMin";

	public const string forceMax = "ForceMax";

	public const string rForceMin = "RForceMin";

	public const string rForceMax = "RForceMax";

	public const string allStep = "allStep";

	public const string allBloodList = "AllBloodList";

	public const string allWeaponDamage = "AllWeaponDamage";

	public const string disWeapon = "DisWeapon";

	public const string advWeapon = "AdvWeapon";

	public const string disElemental = "DisElemental";

	public const string advElemental = "AdvElemental";

	public const string canAttackCD = "canAttackCD";

	public const string effectLoopName = "EffectLoopName";

	public const string effectHitName = "EffectHitName";

	public const string breakableType = "BreakableType";
}
