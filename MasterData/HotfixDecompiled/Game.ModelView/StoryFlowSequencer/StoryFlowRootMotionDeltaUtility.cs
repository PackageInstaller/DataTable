namespace StoryFlowSequencer
{
	public static class StoryFlowRootMotionDeltaUtility
	{
		public unsafe static StoryFlowRootMotionDelta ComputeBranchLocalDelta(StoryFlowTransformState origin, StoryFlowTransformState target, StoryFlowTransformSourceInfo sourceInfo = default(StoryFlowTransformSourceInfo))
		{
			int num = 1;
			int num5 = default;
			Quaternion quaternion2 = default;
			Quaternion quaternion3 = default;
			int num9 = default;
			int num10 = default;
			int num16 = default;
			int num14 = default;
			bool flag = default;
			int num13 = default;
			int num4 = default;
			Vector3 deltaPosition = default;
			Vector3 vector = default;
			int num2 = default;
			Quaternion quaternion = default;
			while (true)
			{
				int num11;
				int num6;
				int num7;
				Quaternion quaternion4;
				int num17;
				Quaternion quaternion6;
				int num12;
				Vector3 vector2;
				switch (num)
				{
				case 13:
					return StoryFlowRootMotionDelta.Identity((sourceInfo));
				case 5:
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ee;
				case 12:
					num6 = num5;
					num7 = 0;
					goto IL_0244;
				case 15:
					quaternion2 = Quaternion.Inverse((quaternion3));
					num = ((!origin.hasPosition) ? 5 : 11);
					break;
				case 14:
				{
					int num8 = num9;
					if (num8 == 0)
					{
						num10 = num8;
						num = 7;
					}
					else
					{
						num10 = num8;
						num = 4;
					}
					break;
				}
				case 10:
					num6 = num5;
					num7 = (target.hasRotation ? 1 : 0);
					goto IL_0244;
				case 16:
					quaternion4 = Quaternion.identity;
					goto IL_01e0;
				case 17:
					num17 = num16;
					quaternion6 = Quaternion.identity;
					goto IL_0270;
				case 0:
				{
					num17 = num16;
					Quaternion quaternion5 = (quaternion2) * (target.rotation);
					quaternion6 = ((Quaternion*)((nint)(&quaternion5)))->normalized;
					goto IL_0270;
				}
				case 8:
					if (origin.hasRotation)
					{
						quaternion4 = origin.rotation;
						goto IL_01e0;
					}
					num = 16;
					break;
				case 3:
				{
					int num15 = num14;
					flag = (byte)num13 != 0;
					if (!flag)
					{
						num16 = num15;
						num = 17;
					}
					else
					{
						num16 = num15;
						num = 0;
					}
					break;
				}
				case 7:
					num12 = num10;
					vector2 = Vector3.zero;
					goto IL_0218;
				case 9:
					if (target.isValid)
					{
						num = 8;
						break;
					}
					goto IL_018e;
				default:
					if (origin.isValid)
					{
						num = 9;
						break;
					}
					goto IL_018e;
				case 4:
					num12 = num10;
					vector2 = (quaternion2) * ((target.position) - (origin.position));
					goto IL_0218;
				case 11:
					num11 = (target.hasPosition ? 1 : 0);
					goto IL_01ee;
				case 6:
				{
					int num3 = num4;
					deltaPosition = vector;
					if (origin.hasRotation)
					{
						num5 = num3;
						num = 10;
					}
					else
					{
						num5 = num3;
						num = 12;
					}
					break;
				}
				case 2:
					{
						int hasPosition = num2;
						Quaternion deltaRotation = quaternion;
						return new StoryFlowRootMotionDelta((byte)hasPosition != 0, deltaPosition, flag, deltaRotation, sourceInfo);
					}
					IL_0244:
					num13 = num7;
					num14 = num6;
					num = 3;
					break;
					IL_018e:
					num = 13;
					break;
					IL_0218:
					vector = vector2;
					num4 = num12;
					num = 6;
					break;
					IL_01ee:
					num9 = num11;
					num = 14;
					break;
					IL_0270:
					quaternion = quaternion6;
					num2 = num17;
					num = 2;
					break;
					IL_01e0:
					quaternion3 = quaternion4;
					num = 15;
					break;
				}
			}
		}
	}
}
