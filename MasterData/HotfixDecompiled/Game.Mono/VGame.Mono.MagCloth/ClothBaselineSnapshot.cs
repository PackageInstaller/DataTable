namespace VGame.Mono.MagCloth
{
	public struct ClothBaselineSnapshot
	{
		public bool defaultEnabled;

		public float blendWeight;

		public float animationPoseRatio;

		public float gravity;

		public float3 gravityDirection;

		public float dampingValue;

		public float radiusValue;

		public bool useMaxDistance;

		public float maxDistanceValue;

		public float worldInertia;

		public float localInertia;

		public ColliderCollisionConstraint.Mode collisionMode;

		public float friction;

		public float windInfluence;

		public float windFrequency;

		public float windTurbulence;

		public float windBlend;

		public float windSynchronization;

		public float windDepthWeight;

		public float windMovingWind;

		public bool followEnable;

		public float followWeight;

		public CullingSettings.CameraCullingMode cameraCullingMode;

		public ColliderComponent[] baseColliders;

		public static ClothBaselineSnapshot Capture(MagicaCloth cloth, bool defaultEnabled)
		{
			int num = 3;
			int num6 = default;
			int num4 = default;
			int num5 = default;
			ColliderComponent[] array2 = default;
			int num3 = default;
			ColliderComponent[] array = default;
			ref ClothBaselineSnapshot reference2 = default;
			ClothSerializeData clothSerializeData = default;
			List<ColliderComponent> colliderList = default;
			ClothBaselineSnapshot result = default;
			ref ClothBaselineSnapshot reference = default;
			int num2 = default;
			while (true)
			{
				ref ClothBaselineSnapshot reference3;
				int num8;
				switch (num)
				{
				case 4:
					num6 = 0;
					goto IL_0100;
				case 1:
					num4 = 0;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_023b;
				case 6:
					array2 = ((num3 > 0) ? new ColliderComponent[num3] : Array.Empty<ColliderComponent>());
					num = 12;
					break;
				case 12:
					array = array2;
					if (num3 > 0)
					{
						num = 1;
						break;
					}
					goto IL_022f;
				case 11:
					reference3 = ref reference2;
					num8 = 0x23965891 ^ 597055631;
					goto IL_0424;
				case 5:
					reference3 = ref reference2;
					num8 = (int)clothSerializeData.cullingSettings.cameraCullingMode;
					goto IL_0424;
				case 9:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0057;
				default:
					clothSerializeData = ((MagicaCloth)(cloth)).SerializeData;
					colliderList = clothSerializeData.colliderCollisionConstraint.colliderList;
					num3 = 0;
					if (colliderList != null)
					{
						num = 4;
						break;
					}
					goto IL_00e2;
				case 10:
					if ((UnityEngine.Object)(colliderList[num6]) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0057;
				case 2:
					num6 += 1;
					goto IL_0100;
				case 16:
					if (num5 < colliderList.Count)
					{
						num = 0;
						break;
					}
					goto IL_022f;
				case 14:
				{
					ColliderComponent[] array3 = array;
					int num7 = num4;
					num4 = num7 + (1);
					array3[num7] = colliderList[num5];
					goto IL_01bc;
				}
				case 15:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_023b;
				case 0:
					if ((UnityEngine.Object)(colliderList[num5]) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_01bc;
				case 8:
					if (num6 < colliderList.Count)
					{
						num = 10;
						break;
					}
					goto IL_00e2;
				case 7:
					result = new ClothBaselineSnapshot
					{
						defaultEnabled = defaultEnabled,
						blendWeight = clothSerializeData.blendWeight,
						animationPoseRatio = clothSerializeData.animationPoseRatio,
						gravity = clothSerializeData.gravity,
						gravityDirection = clothSerializeData.gravityDirection,
						dampingValue = clothSerializeData.damping.value,
						radiusValue = clothSerializeData.radius.value,
						useMaxDistance = clothSerializeData.motionConstraint.useMaxDistance,
						maxDistanceValue = clothSerializeData.motionConstraint.maxDistance.value,
						worldInertia = clothSerializeData.inertiaConstraint.worldInertia,
						localInertia = clothSerializeData.inertiaConstraint.localInertia,
						collisionMode = clothSerializeData.colliderCollisionConstraint.mode,
						friction = clothSerializeData.colliderCollisionConstraint.friction,
						windInfluence = clothSerializeData.wind.influence,
						windFrequency = clothSerializeData.wind.frequency,
						windTurbulence = clothSerializeData.wind.turbulence,
						windBlend = clothSerializeData.wind.blend,
						windSynchronization = clothSerializeData.wind.synchronization,
						windDepthWeight = clothSerializeData.wind.depthWeight,
						windMovingWind = clothSerializeData.wind.movingWind,
						followEnable = clothSerializeData.followConstraint.enable,
						followWeight = clothSerializeData.followConstraint.weight
					};
					if (clothSerializeData.cullingSettings == null)
					{
						reference2 = ref result;
						num = 11;
					}
					else
					{
						reference2 = ref result;
						num = 5;
					}
					break;
				case 13:
					{
						reference.cameraCullingMode = (CullingSettings.CameraCullingMode)num2;
						result.baseColliders = array;
						return result;
					}
					IL_022f:
					num = 7;
					break;
					IL_01bc:
					num = 15;
					break;
					IL_0100:
					num = 8;
					break;
					IL_023b:
					num = 16;
					break;
					IL_00e2:
					num = 6;
					break;
					IL_0057:
					num = 2;
					break;
					IL_0424:
					num2 = num8;
					reference = ref reference3;
					num = 13;
					break;
				}
			}
		}

		public void RestoreTo(MagicaCloth cloth)
		{
			int num2 = default;
			List<ColliderComponent> colliderList = default;
			ClothSerializeData clothSerializeData = default;
						goto __obf_state_449_default;
			__obf_state_449_2:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0099;
			__obf_state_449_default:
				if ((UnityEngine.Object)(cloth) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_449_6;
			__obf_state_449_3:
				colliderList = clothSerializeData.colliderCollisionConstraint.colliderList;
				colliderList.Clear();
				if (baseColliders != null)
				{
					goto __obf_state_449_2;
				}
				return;
			__obf_state_449_7:
				clothSerializeData.cullingSettings.cameraCullingMode = cameraCullingMode;
				goto IL_0277;
			__obf_state_449_0:
				num2 += 1;
				goto IL_0099;
			__obf_state_449_8:
				colliderList.Add(baseColliders[num2]);
				goto IL_00bf;
			__obf_state_449_6:
				clothSerializeData = ((MagicaCloth)(cloth)).SerializeData;
				clothSerializeData.blendWeight = blendWeight;
				clothSerializeData.animationPoseRatio = animationPoseRatio;
				clothSerializeData.gravity = gravity;
				clothSerializeData.gravityDirection = gravityDirection;
				clothSerializeData.damping.value = dampingValue;
				clothSerializeData.radius.value = radiusValue;
				clothSerializeData.motionConstraint.useMaxDistance = useMaxDistance;
				clothSerializeData.motionConstraint.maxDistance.value = maxDistanceValue;
				clothSerializeData.inertiaConstraint.worldInertia = worldInertia;
				clothSerializeData.inertiaConstraint.localInertia = localInertia;
				clothSerializeData.colliderCollisionConstraint.mode = collisionMode;
				clothSerializeData.colliderCollisionConstraint.friction = friction;
				clothSerializeData.wind.influence = windInfluence;
				clothSerializeData.wind.frequency = windFrequency;
				clothSerializeData.wind.turbulence = windTurbulence;
				clothSerializeData.wind.blend = windBlend;
				clothSerializeData.wind.synchronization = windSynchronization;
				clothSerializeData.wind.depthWeight = windDepthWeight;
				clothSerializeData.wind.movingWind = windMovingWind;
				clothSerializeData.followConstraint.enable = followEnable;
				clothSerializeData.followConstraint.weight = followWeight;
				if (clothSerializeData.cullingSettings != null)
				{
					goto __obf_state_449_7;
				}
				goto IL_0277;
			__obf_state_449_4:
				if ((UnityEngine.Object)(baseColliders[num2]) != (UnityEngine.Object)(null))
				{
					goto __obf_state_449_8;
				}
				goto IL_00bf;
			__obf_state_449_1:
				{
					if (num2 < baseColliders.Length)
					{
						goto __obf_state_449_4;
					}
					return;
				}
			IL_0099:
				goto __obf_state_449_1;
			IL_00bf:
				goto __obf_state_449_0;
			IL_0277:
				goto __obf_state_449_3;


		}
	}
}
