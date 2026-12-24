namespace StoryFlowSequencer
{
	public static class StoryFlowRootMotionSampleResolver
	{
		public unsafe static bool TrySampleAccumulated(StoryFlowRootMotionAsset asset, float sourceTime, StoryFlowSourcePlaybackMode playbackMode, bool mirror, StoryFlowMirrorFlipAxis mirrorFlipAxis, out StoryFlowRootMotionSample sample)
		{
						goto __obf_state_235_default;
			__obf_state_235_3:
				{
					float sampleTime = sample.sampleTime;
					bool hasPosition = sample.hasPosition;
					Vector3 deltaPosition = StoryFlowMathUtility.MirrorPosition((sample.deltaPosition), (StoryFlowMirrorFlipAxis)((int)mirrorFlipAxis));
					bool hasRotation = sample.hasRotation;
					Quaternion quaternion = StoryFlowMathUtility.MirrorRotation((sample.deltaRotation), (StoryFlowMirrorFlipAxis)((int)mirrorFlipAxis));
					sample = new StoryFlowRootMotionSample(sampleTime, hasPosition, deltaPosition, hasRotation, ((Quaternion*)((nint)(&quaternion)))->normalized);
					goto IL_001e;
				}
			__obf_state_235_default:
				if (StoryFlowRootMotionSampleResolver.TrySampleAccumulatedRaw((StoryFlowRootMotionAsset)(asset), (sourceTime), (StoryFlowSourcePlaybackMode)((int)playbackMode), out sample))
				{
					if (mirror)
					{
						goto __obf_state_235_3;
					}
					goto IL_001e;
				}
				goto __obf_state_235_2;
			__obf_state_235_2:
				return (byte)(0) != 0;
			__obf_state_235_0:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_001e:
				goto __obf_state_235_0;


		}

		private unsafe static bool TrySampleAccumulatedRaw(StoryFlowRootMotionAsset asset, float sourceTime, StoryFlowSourcePlaybackMode playbackMode, out StoryFlowRootMotionSample sample)
		{
			int num = 7;
			ref StoryFlowRootMotionSample reference6 = default;
			float num17 = default;
			int num16 = default;
			Vector3 vector3 = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample2 = default;
			Vector3 vector2 = default;
			int num13 = default;
			float num11 = default;
			ref StoryFlowRootMotionSample reference5 = default;
			ref StoryFlowRootMotionSample reference3 = default;
			float num8 = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample = default;
			int num6 = default;
			int num2 = default;
			float num3 = default;
			float num4 = default;
			Quaternion quaternion = default;
			float num5 = default;
			ref StoryFlowRootMotionSample reference = default;
			float sampleTime = default;
			int hasPosition = default;
			Vector3 deltaPosition = default;
			int hasRotation = default;
			while (true)
			{
				ref StoryFlowRootMotionSample reference2;
				float num7;
				int num9;
				ref StoryFlowRootMotionSample reference4;
				float num10;
				int num12;
				Vector3 vector;
				int num14;
				switch (num)
				{
				case 5:
				{
					ref StoryFlowRootMotionSample reference7 = ref reference6;
					float num18 = num17;
					int num19 = num16;
					Vector3 vector4 = vector3;
					if (!storyFlowRootMotionSample2.hasRotation)
					{
						vector2 = vector4;
						num13 = num19;
						num11 = num18;
						reference5 = ref reference7;
						num = 25;
					}
					else
					{
						vector2 = vector4;
						num13 = num19;
						num11 = num18;
						reference5 = ref reference7;
						num = 9;
					}
					break;
				}
				case 28:
					reference2 = ref reference3;
					num7 = num8;
					num9 = (storyFlowRootMotionSample.hasPosition ? 1 : 0);
					goto IL_047a;
				case 1:
					num = ((num6 >= num2) ? 22 : 14);
					break;
				default:
					sample = default;
					if (!(UnityEngine.Object)(asset) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_039b;
				case 6:
					return ((StoryFlowRootMotionAsset)(asset)).TrySample((num3), out sample);
				case 0:
					num4 = ((StoryFlowRootMotionAsset)(asset)).curveDuration;
					num3 = Mathf.Max((1913848805), (sourceTime));
					if (num3 <= num4)
					{
						num = 6;
					}
					else
					{
						num = ((playbackMode != StoryFlowSourcePlaybackMode.Loop) ? 15 : 20);
					}
					break;
				case 27:
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0377;
				case 22:
					if (storyFlowRootMotionSample.hasPosition)
					{
						num = 17;
						break;
					}
					goto IL_014f;
				case 12:
					if (storyFlowRootMotionSample2.hasRotation)
					{
						num = 19;
						break;
					}
					goto IL_044e;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					if (storyFlowRootMotionSample2.hasPosition)
					{
						num = 4;
						break;
					}
					goto IL_01da;
				case 3:
					vector3 = Vector3.zero;
					quaternion = Quaternion.identity;
					num6 = 0;
					goto IL_0377;
				case 13:
					if (((StoryFlowRootMotionAsset)(asset)).TrySample((num4), out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample2))))
					{
						num = 16;
						break;
					}
					goto IL_00d7;
				case 23:
					if (storyFlowRootMotionSample.hasRotation)
					{
						num = 18;
						break;
					}
					goto IL_0383;
				case 10:
					if (!(((StoryFlowRootMotionAsset)(asset)).curveDuration <= 1913848805))
					{
						num = 0;
						break;
					}
					goto IL_039b;
				case 26:
				{
					float num15 = num3;
					if (!storyFlowRootMotionSample2.hasPosition)
					{
						num8 = num15;
						reference3 = ref sample;
						num = 28;
					}
					else
					{
						num8 = num15;
						reference3 = ref sample;
						num = 11;
					}
					break;
				}
				case 4:
					vector3 = (vector3) + ((quaternion) * (storyFlowRootMotionSample2.deltaPosition));
					goto IL_01da;
				case 17:
					vector3 = (vector3) + ((quaternion) * (storyFlowRootMotionSample.deltaPosition));
					goto IL_014f;
				case 19:
					quaternion = (quaternion) * (storyFlowRootMotionSample2.deltaRotation);
					goto IL_044e;
				case 15:
					return ((StoryFlowRootMotionAsset)(asset)).TrySample((StoryFlowSourcePlaybackUtility.MapTimeBeyondSourceLength((num3), (num4), (StoryFlowSourcePlaybackMode)((int)playbackMode))), out sample);
				case 21:
					num2 = Mathf.Max((0), (num2 - (1)));
					num5 = num4;
					goto IL_01ce;
				case 8:
					return (byte)(0) != 0;
				case 9:
					reference4 = ref reference5;
					num10 = num11;
					num12 = num13;
					vector = vector2;
					num14 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_04b4;
				case 25:
					reference4 = ref reference5;
					num10 = num11;
					num12 = num13;
					vector = vector2;
					num14 = (storyFlowRootMotionSample.hasRotation ? 1 : 0);
					goto IL_04b4;
				case 18:
					quaternion = (quaternion) * (storyFlowRootMotionSample.deltaRotation);
					goto IL_0383;
				case 16:
					if (((StoryFlowRootMotionAsset)(asset)).TrySample((num5), out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample))))
					{
						num = 3;
						break;
					}
					goto IL_00d7;
				case 11:
					reference2 = ref reference3;
					num7 = num8;
					num9 = 1;
					goto IL_047a;
				case 20:
					num2 = Mathf.FloorToInt((num3 / num4));
					num5 = ExprUtility.Subtract((num3), ((float)num2 * num4));
					if (num5 <= 240918158)
					{
						num = 21;
						break;
					}
					goto IL_01ce;
				case 24:
					{
						reference = new StoryFlowRootMotionSample(sampleTime, (byte)hasPosition != 0, deltaPosition, (byte)hasRotation != 0, ((Quaternion*)((nint)(&quaternion)))->normalized);
						return (byte)(1) != 0;
					}
					IL_0377:
					num = 1;
					break;
					IL_04b4:
					hasRotation = num14;
					deltaPosition = vector;
					hasPosition = num12;
					sampleTime = num10;
					reference = ref reference4;
					num = 24;
					break;
					IL_01ce:
					num = 13;
					break;
					IL_039b:
					num = 8;
					break;
					IL_047a:
					num16 = num9;
					num17 = num7;
					reference6 = ref reference2;
					num = 5;
					break;
					IL_0383:
					num = 26;
					break;
					IL_00d7:
					num = 2;
					break;
					IL_01da:
					num = 12;
					break;
					IL_044e:
					num = 27;
					break;
					IL_014f:
					num = 23;
					break;
				}
			}
		}

		public unsafe static StoryFlowTransformState ResolveFromAnchor(Vector3 originPosition, Quaternion originRotation, StoryFlowRootMotionSample anchorSample, StoryFlowRootMotionSample sample)
		{
			int num = 0;
			Quaternion quaternion = default;
			Quaternion quaternion2 = default;
			Vector3 vector = default;
			Quaternion quaternion3 = default;
			while (true)
			{
				Quaternion quaternion4;
				switch (num)
				{
				case 1:
					quaternion = originRotation;
					if (sample.hasRotation)
					{
						num = 6;
						break;
					}
					goto IL_0061;
				case 2:
					quaternion4 = Quaternion.identity;
					goto IL_012e;
				case 4:
				{
					Vector3 vector2 = (Quaternion.Inverse((quaternion2))) * ((sample.deltaPosition) - (anchorSample.deltaPosition));
					vector = (vector) + ((originRotation) * (vector2));
					goto IL_002f;
				}
				case 6:
					quaternion = (quaternion) * ((Quaternion.Inverse((quaternion2))) * (sample.deltaRotation));
					goto IL_0061;
				default:
					if (anchorSample.hasRotation)
					{
						quaternion4 = anchorSample.deltaRotation;
						goto IL_012e;
					}
					num = 2;
					break;
				case 5:
					quaternion2 = quaternion3;
					vector = originPosition;
					if (sample.hasPosition)
					{
						num = 4;
						break;
					}
					goto IL_002f;
				case 3:
					{
						return new StoryFlowTransformState(sample.hasPosition, vector, sample.hasRotation, ((Quaternion*)((nint)(&quaternion)))->normalized);
					}
					IL_012e:
					quaternion3 = quaternion4;
					num = 5;
					break;
					IL_0061:
					num = 3;
					break;
					IL_002f:
					num = 1;
					break;
				}
			}
		}

		public unsafe static StoryFlowTransformState ResolveFromPrevious(Vector3 originPosition, Quaternion originRotation, StoryFlowTransformState previousState, StoryFlowRootMotionSample previousSample, StoryFlowRootMotionSample sample)
		{
			int num = 7;
			Vector3 vector6 = default;
			Quaternion quaternion = default;
			Quaternion quaternion4 = default;
			Vector3 vector7 = default;
			Quaternion quaternion9 = default;
			Vector3 vector = default;
			Vector3 vector3 = default;
			Quaternion quaternion8 = default;
			Quaternion quaternion3 = default;
			while (true)
			{
				Quaternion quaternion6;
				Vector3 vector2;
				Quaternion quaternion2;
				Quaternion quaternion5;
				switch (num)
				{
				case 0:
					if (previousSample.hasRotation)
					{
						quaternion6 = previousSample.deltaRotation;
						goto IL_01e8;
					}
					num = 1;
					break;
				default:
					vector6 = ((!previousState.hasPosition) ? originPosition : previousState.position);
					num = 11;
					break;
				case 5:
					quaternion = quaternion4;
					if (sample.hasRotation)
					{
						num = 12;
						break;
					}
					goto IL_00f8;
				case 8:
				{
					Vector3 vector8 = vector7;
					quaternion4 = quaternion9;
					vector = vector8;
					if (sample.hasPosition)
					{
						num = 0;
						break;
					}
					goto IL_0142;
				}
				case 9:
					vector2 = vector3;
					quaternion2 = previousState.rotation;
					goto IL_01d8;
				case 6:
					quaternion5 = Quaternion.identity;
					goto IL_01f6;
				case 1:
					quaternion6 = Quaternion.identity;
					goto IL_01e8;
				case 2:
				{
					Quaternion quaternion7 = quaternion8;
					quaternion = (quaternion) * ((Quaternion.Inverse((quaternion7))) * (sample.deltaRotation));
					goto IL_00f8;
				}
				case 11:
				{
					Vector3 vector5 = vector6;
					if (!previousState.hasRotation)
					{
						vector3 = vector5;
						num = 4;
					}
					else
					{
						vector3 = vector5;
						num = 9;
					}
					break;
				}
				case 12:
					if (!previousSample.hasRotation)
					{
						num = 6;
						break;
					}
					quaternion5 = previousSample.deltaRotation;
					goto IL_01f6;
				case 10:
				{
					Vector3 vector4 = (Quaternion.Inverse((quaternion3))) * ((sample.deltaPosition) - (previousSample.deltaPosition));
					vector = (vector) + ((quaternion4) * (vector4));
					goto IL_0142;
				}
				case 4:
					vector2 = vector3;
					quaternion2 = originRotation;
					goto IL_01d8;
				case 3:
					{
						return new StoryFlowTransformState(sample.hasPosition, vector, sample.hasRotation, ((Quaternion*)((nint)(&quaternion)))->normalized);
					}
					IL_01e8:
					quaternion3 = quaternion6;
					num = 10;
					break;
					IL_00f8:
					num = 3;
					break;
					IL_01f6:
					quaternion8 = quaternion5;
					num = 2;
					break;
					IL_01d8:
					quaternion9 = quaternion2;
					vector7 = vector2;
					num = 8;
					break;
					IL_0142:
					num = 5;
					break;
				}
			}
		}
	}
}
