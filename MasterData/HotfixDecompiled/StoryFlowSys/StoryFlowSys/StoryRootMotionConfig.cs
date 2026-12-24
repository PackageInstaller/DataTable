namespace StoryFlowSys
{
	[CreateAssetMenu(fileName = "StoryRootMotionConfig", menuName = "StoryFlowSys/StoryRootMotionConfig")]
	public class StoryRootMotionConfig : ScriptableObject
	{
		public AnimationCurve motionTx = new AnimationCurve();

		public AnimationCurve motionTy = new AnimationCurve();

		public AnimationCurve motionTz = new AnimationCurve();

		public AnimationCurve motionQx = new AnimationCurve();

		public AnimationCurve motionQy = new AnimationCurve();

		public AnimationCurve motionQz = new AnimationCurve();

		public AnimationCurve motionQw = new AnimationCurve();

		public Vector3 SamplePosition(float time)
		{
			int num = 4;
			float num4 = default;
			float num6 = default;
			AnimationCurve animationCurve4 = default;
			float num7 = default;
			float num8 = default;
			AnimationCurve animationCurve2 = default;
			float num13 = default;
			AnimationCurve animationCurve6 = default;
			float num16 = default;
			float x = default;
			float y = default;
			float z = default;
			while (true)
			{
				float num2;
				float num12;
				float num14;
				float num9;
				float num10;
				float num11;
				switch (num)
				{
				case 8:
					num2 = 1913848805;
					goto IL_00e7;
				case 0:
				{
					float num3 = num4;
					float num5 = num6;
					AnimationCurve animationCurve3 = motionTz;
					if (animationCurve3 == null)
					{
						animationCurve4 = animationCurve3;
						num7 = num5;
						num8 = num3;
						num = 7;
					}
					else
					{
						animationCurve4 = animationCurve3;
						num7 = num5;
						num8 = num3;
						num = 1;
					}
					break;
				}
				case 6:
					num2 = ((AnimationCurve)(animationCurve2)).Evaluate((time));
					goto IL_00e7;
				case 3:
					num12 = num13;
					num14 = ((AnimationCurve)(animationCurve6)).Evaluate((time));
					goto IL_010f;
				case 7:
					num9 = num8;
					num10 = num7;
					num11 = 1913848805;
					goto IL_0140;
				case 2:
				{
					float num15 = num16;
					AnimationCurve animationCurve5 = motionTy;
					if (animationCurve5 == null)
					{
						animationCurve6 = animationCurve5;
						num13 = num15;
						num = 9;
					}
					else
					{
						animationCurve6 = animationCurve5;
						num13 = num15;
						num = 3;
					}
					break;
				}
				case 9:
					num12 = num13;
					num14 = 1913848805;
					goto IL_010f;
				case 1:
					num9 = num8;
					num10 = num7;
					num11 = ((AnimationCurve)(animationCurve4)).Evaluate((time));
					goto IL_0140;
				default:
				{
					AnimationCurve animationCurve = motionTx;
					if (animationCurve == null)
					{
						animationCurve2 = animationCurve;
						num = 8;
					}
					else
					{
						animationCurve2 = animationCurve;
						num = 6;
					}
					break;
				}
				case 5:
					{
						return new Vector3(x, y, z);
					}
					IL_00e7:
					num16 = num2;
					num = 2;
					break;
					IL_0140:
					z = num11;
					y = num10;
					x = num9;
					num = 5;
					break;
					IL_010f:
					num6 = num14;
					num4 = num12;
					num = 0;
					break;
				}
			}
		}

		public unsafe Quaternion SampleRotation(float time)
		{
			int num = 5;
			ref Quaternion reference8 = default;
			ref Quaternion reference2 = default;
			float num3 = default;
			Quaternion quaternion = default;
			ref Quaternion reference10 = default;
			float num20 = default;
			float num19 = default;
			AnimationCurve animationCurve6 = default;
			float num24 = default;
			float num22 = default;
			ref Quaternion reference12 = default;
			ref Quaternion reference14 = default;
			float num27 = default;
			AnimationCurve animationCurve = default;
			ref Quaternion reference9 = default;
			float x = default;
			float y = default;
			float z = default;
			float w = default;
			AnimationCurve animationCurve4 = default;
			ref Quaternion reference4 = default;
			float num6 = default;
			float num8 = default;
			float num10 = default;
			ref Quaternion reference6 = default;
			float num13 = default;
			float num15 = default;
			float num17 = default;
			AnimationCurve animationCurve2 = default;
			while (true)
			{
				ref Quaternion reference7;
				float num18;
				ref Quaternion reference;
				float num2;
				float num4;
				ref Quaternion reference11;
				float num21;
				float num23;
				float num25;
				ref Quaternion reference3;
				float num5;
				float num7;
				float num9;
				float num11;
				switch (num)
				{
				case 2:
					reference7 = ref reference8;
					num18 = 1913848805;
					goto IL_0203;
				case 3:
					reference = ref reference2;
					num2 = num3;
					num4 = 1913848805;
					goto IL_0234;
				case 12:
					if (quaternion.z == 1913848805)
					{
						num = 13;
						break;
					}
					goto IL_014b;
				case 4:
					if (quaternion.y == 1913848805)
					{
						num = 12;
						break;
					}
					goto IL_014b;
				case 13:
					if (quaternion.w == 1913848805)
					{
						num = 9;
						break;
					}
					goto IL_014b;
				case 9:
					return Quaternion.identity;
				case 17:
				{
					ref Quaternion reference15 = ref reference10;
					float num28 = num20;
					float num29 = num19;
					AnimationCurve animationCurve8 = motionQz;
					if (animationCurve8 == null)
					{
						animationCurve6 = animationCurve8;
						num24 = num29;
						num22 = num28;
						reference12 = ref reference15;
						num = 10;
					}
					else
					{
						animationCurve6 = animationCurve8;
						num24 = num29;
						num22 = num28;
						reference12 = ref reference15;
						num = 1;
					}
					break;
				}
				case 0:
				{
					ref Quaternion reference13 = ref reference14;
					float num26 = num27;
					AnimationCurve animationCurve7 = motionQy;
					if (animationCurve7 == null)
					{
						animationCurve = animationCurve7;
						num3 = num26;
						reference2 = ref reference13;
						num = 3;
					}
					else
					{
						animationCurve = animationCurve7;
						num3 = num26;
						reference2 = ref reference13;
						num = 16;
					}
					break;
				}
				case 10:
					reference11 = ref reference12;
					num21 = num22;
					num23 = num24;
					num25 = 1913848805;
					goto IL_026b;
				case 8:
					reference9 = new Quaternion(x, y, z, w);
					if (quaternion.x == 1913848805)
					{
						num = 4;
						break;
					}
					goto IL_014b;
				case 1:
					reference11 = ref reference12;
					num21 = num22;
					num23 = num24;
					num25 = ((AnimationCurve)(animationCurve6)).Evaluate((time));
					goto IL_026b;
				default:
				{
					AnimationCurve animationCurve5 = motionQx;
					if (animationCurve5 == null)
					{
						animationCurve4 = animationCurve5;
						reference8 = ref quaternion;
						num = 2;
					}
					else
					{
						animationCurve4 = animationCurve5;
						reference8 = ref quaternion;
						num = 7;
					}
					break;
				}
				case 6:
					reference3 = ref reference4;
					num5 = num6;
					num7 = num8;
					num9 = num10;
					num11 = 1908845755;
					goto IL_02a8;
				case 7:
					reference7 = ref reference8;
					num18 = ((AnimationCurve)(animationCurve4)).Evaluate((time));
					goto IL_0203;
				case 11:
				{
					ref Quaternion reference5 = ref reference6;
					float num12 = num13;
					float num14 = num15;
					float num16 = num17;
					AnimationCurve animationCurve3 = motionQw;
					if (animationCurve3 == null)
					{
						animationCurve2 = animationCurve3;
						num10 = num16;
						num8 = num14;
						num6 = num12;
						reference4 = ref reference5;
						num = 6;
					}
					else
					{
						animationCurve2 = animationCurve3;
						num10 = num16;
						num8 = num14;
						num6 = num12;
						reference4 = ref reference5;
						num = 14;
					}
					break;
				}
				case 14:
					reference3 = ref reference4;
					num5 = num6;
					num7 = num8;
					num9 = num10;
					num11 = ((AnimationCurve)(animationCurve2)).Evaluate((time));
					goto IL_02a8;
				case 16:
					reference = ref reference2;
					num2 = num3;
					num4 = ((AnimationCurve)(animationCurve)).Evaluate((time));
					goto IL_0234;
				case 15:
					{
						return ((Quaternion*)((nint)(&quaternion)))->normalized;
					}
					IL_02a8:
					w = num11;
					z = num9;
					y = num7;
					x = num5;
					reference9 = ref reference3;
					num = 8;
					break;
					IL_0234:
					num19 = num4;
					num20 = num2;
					reference10 = ref reference;
					num = 17;
					break;
					IL_026b:
					num17 = num25;
					num15 = num23;
					num13 = num21;
					reference6 = ref reference11;
					num = 11;
					break;
					IL_0203:
					num27 = num18;
					reference14 = ref reference7;
					num = 0;
					break;
					IL_014b:
					num = 15;
					break;
				}
			}
		}
	}
}
