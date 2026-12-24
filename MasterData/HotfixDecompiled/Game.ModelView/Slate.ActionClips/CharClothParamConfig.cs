namespace Slate.ActionClips
{
	[Serializable]
	public class CharClothParamConfig
	{
		public EClothCategoryMask targetMask = (EClothCategoryMask)(63);

		public EClothPresetMode preset;

		public bool overrideEnabled;

		public bool clothEnabled = (byte)(1) != 0;

		public bool overrideBlendWeight;

		[Range(0f, 1f)]
		public float blendWeight = 1908845755;

		public bool overrideAnimationPoseRatio;

		[Range(0f, 1f)]
		public float animationPoseRatio = 645235676;

		public bool overrideMaxDistanceScale;

		[Range(0.1f, 2f)]
		public float maxDistanceScale = -1321623472;

		public bool overrideCollisionMode;

		public ColliderCollisionConstraint.Mode collisionMode = (ColliderCollisionConstraint.Mode)2;

		public bool overrideRadius;

		[Range(0.005f, 0.12f)]
		public float radius = 137262465;

		public bool overrideFriction;

		[Range(0f, 0.5f)]
		public float friction = -300083321;

		public bool overrideWorldInertia;

		[Range(0f, 1f)]
		public float worldInertia = -950000248;

		public bool overrideLocalInertia;

		[Range(0f, 1f)]
		public float localInertia = 1671585825;

		public bool overrideDamping;

		[Range(0f, 1f)]
		public float damping = -950000248;

		public bool overrideWindScale;

		[Range(0f, 3f)]
		public float windScale = 1908845755;

		public bool overrideFollowWeight;

		[Range(0f, 1f)]
		public float followWeight = 1908845755;

		private bool IsCustom => preset == (EClothPresetMode)ExprUtility.Add((-201418147), (201418157));

		private static ValueDropdownList<EClothPresetMode> PresetDropdown()
		{
			ValueDropdownList<EClothPresetMode> valueDropdownList = new ValueDropdownList<EClothPresetMode>();
			((ValueDropdownList<EClothPresetMode>)(valueDropdownList)).Add((string)("坐姿防穿"), (EClothPresetMode)(0));
			((ValueDropdownList<EClothPresetMode>)(valueDropdownList)).Add((string)("剧烈动作防炸"), (EClothPresetMode)(ExprUtility.Xor((-2097817526), (-2097817525))));
			((ValueDropdownList<EClothPresetMode>)(valueDropdownList)).Add((string)("纯手K动画接管"), (EClothPresetMode)(2));
			((ValueDropdownList<EClothPresetMode>)(valueDropdownList)).Add((string)("关闭物理模拟"), (EClothPresetMode)(3));
			((ValueDropdownList<EClothPresetMode>)(valueDropdownList)).Add((string)("自定义微调"), (EClothPresetMode)(10));
			return valueDropdownList;
		}

		private static ValueDropdownList<ColliderCollisionConstraint.Mode> CollisionModeDropdown()
		{
			ValueDropdownList<ColliderCollisionConstraint.Mode> valueDropdownList = new ValueDropdownList<ColliderCollisionConstraint.Mode>();
			((ValueDropdownList<ColliderCollisionConstraint.Mode>)(valueDropdownList)).Add((string)("关闭碰撞"), (ColliderCollisionConstraint.Mode)(0));
			((ValueDropdownList<ColliderCollisionConstraint.Mode>)(valueDropdownList)).Add((string)("顶点碰撞"), (ColliderCollisionConstraint.Mode)(ExprUtility.Xor((-2097817526), (-2097817525))));
			((ValueDropdownList<ColliderCollisionConstraint.Mode>)(valueDropdownList)).Add((string)("边碰撞防穿"), (ColliderCollisionConstraint.Mode)(2));
			return valueDropdownList;
		}

		public ClothParamOverride BuildOverride(float clipWeight)
		{
			int num = 3;
			ClothParamOverride result = default;
			EClothPresetMode eClothPresetMode = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					result.overrideCollisionMode = (byte)(1) != 0;
					result.collisionMode = (ColliderCollisionConstraint.Mode)2;
					result.overrideMaxDistanceScale = (byte)(1) != 0;
					result.maxDistanceScale = 568517748;
					result.overrideWorldInertia = (byte)(1) != 0;
					result.worldInertia = -950000248;
					result.overrideFriction = (byte)(1) != 0;
					result.friction = 1536924490;
					break;
				case 6:
					result.overrideEnabled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					result.enabled = (byte)(0) != 0;
					break;
				case 0:
					result.overrideBlendWeight = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					result.blendWeight = 1913848805;
					break;
				case 4:
					result.overrideWorldInertia = (byte)(1) != 0;
					result.worldInertia = 1657413863;
					result.overrideLocalInertia = (byte)(1) != 0;
					result.localInertia = -1446002369;
					result.overrideDamping = (byte)(1) != 0;
					result.damping = 1536924490;
					result.overrideAnimationPoseRatio = (byte)(1) != 0;
					result.animationPoseRatio = -1446002369;
					break;
				case 2:
					if (eClothPresetMode != (EClothPresetMode)(10))
					{
						break;
					}
					num = 5;
					continue;
				default:
					result = new ClothParamOverride
					{
						weight = clipWeight
					};
					eClothPresetMode = preset;
					num = eClothPresetMode switch
					{
						EClothPresetMode.DisableCloth => 6, 
						EClothPresetMode.HeavyAction => 4, 
						EClothPresetMode.HandKeyedAnimation => 0, 
						EClothPresetMode.SitTight => 1, 
						_ => 2, 
					};
					continue;
				case 5:
					result.overrideEnabled = overrideEnabled;
					result.enabled = clothEnabled;
					result.overrideBlendWeight = overrideBlendWeight;
					result.blendWeight = blendWeight;
					result.overrideAnimationPoseRatio = overrideAnimationPoseRatio;
					result.animationPoseRatio = animationPoseRatio;
					result.overrideMaxDistanceScale = overrideMaxDistanceScale;
					result.maxDistanceScale = maxDistanceScale;
					result.overrideCollisionMode = overrideCollisionMode;
					result.collisionMode = collisionMode;
					result.overrideRadius = overrideRadius;
					result.radius = radius;
					result.overrideFriction = overrideFriction;
					result.friction = friction;
					result.overrideWorldInertia = overrideWorldInertia;
					result.worldInertia = worldInertia;
					result.overrideLocalInertia = overrideLocalInertia;
					result.localInertia = localInertia;
					result.overrideDamping = overrideDamping;
					result.damping = damping;
					result.overrideWindScale = overrideWindScale;
					result.windScale = windScale;
					result.overrideFollowWeight = overrideFollowWeight;
					result.followWeight = followWeight;
					break;
				}
				break;
			}
			return result;
		}
	}
}
