namespace StoryFlowSequencer
{
	internal static class StoryFlowRootMotionTimeSampler
	{
		private readonly struct TimePose(Vector3 position, Quaternion rotation, bool hasAccumulatedPositionMotion, bool hasAccumulatedRotationMotion)
		{
			public readonly Vector3 position = position;

			public readonly Quaternion rotation = rotation;

			public readonly bool hasAccumulatedPositionMotion = hasAccumulatedPositionMotion;

			public readonly bool hasAccumulatedRotationMotion = hasAccumulatedRotationMotion;
		}

		public static bool TryResolveDelta(IReadOnlyList<StoryFlowRootMotionClipSnapshot> orderedClipSnapshots, float fromRootTime, float toRootTime, StoryFlowTransformSourceInfo sourceInfo, List<StoryFlowRootMotionTimeClipContext> contextBuffer, out StoryFlowRootMotionDelta delta)
		{
			int num = 8;
			TimePose timePose = default;
			ref StoryFlowRootMotionDelta reference4 = default;
			int num7 = default;
			Vector3 vector2 = default;
			bool flag = default;
			int num11 = default;
			Vector3 vector4 = default;
			int num9 = default;
			ref StoryFlowRootMotionDelta reference6 = default;
			bool flag3 = default;
			int num12 = default;
			TimePose timePose2 = default;
			StoryFlowRootMotionDelta storyFlowRootMotionDelta = default;
			ref StoryFlowRootMotionDelta reference3 = default;
			int num5 = default;
			int num3 = default;
			ref StoryFlowRootMotionDelta reference = default;
			int hasPosition = default;
			Vector3 deltaPosition = default;
			int hasRotation = default;
			Quaternion deltaRotation = default;
			while (true)
			{
				int num6;
				ref StoryFlowRootMotionDelta reference5;
				int num8;
				Vector3 vector3;
				int num10;
				Quaternion quaternion;
				ref StoryFlowRootMotionDelta reference2;
				int num4;
				Vector3 vector;
				int num2;
				switch (num)
				{
				case 16:
					num = ((fromRootTime != toRootTime) ? 13 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				default:
					delta = StoryFlowRootMotionDelta.Identity((sourceInfo));
					num = ((orderedClipSnapshots != null && contextBuffer != null) ? 16 : 0);
					break;
				case 7:
					num6 = (timePose.hasAccumulatedPositionMotion ? 1 : 0);
					goto IL_0226;
				case 12:
					num6 = 1;
					goto IL_0226;
				case 0:
					return (byte)(0) != 0;
				case 2:
				{
					ref StoryFlowRootMotionDelta reference7 = ref reference4;
					int num13 = num7;
					Vector3 vector5 = vector2;
					bool flag4 = flag;
					if (!flag)
					{
						num11 = (flag4 ? 1 : 0);
						vector4 = vector5;
						num9 = num13;
						reference6 = ref reference7;
						num = 1;
					}
					else
					{
						num11 = (flag4 ? 1 : 0);
						vector4 = vector5;
						num9 = num13;
						reference6 = ref reference7;
						num = 10;
					}
					break;
				}
				case 1:
					reference5 = ref reference6;
					num8 = num9;
					vector3 = vector4;
					num10 = num11;
					quaternion = Quaternion.identity;
					goto IL_029c;
				case 3:
					flag3 = (byte)num12 != 0;
					num = ((!timePose2.hasAccumulatedRotationMotion) ? 6 : 15);
					break;
				case 10:
					reference5 = ref reference6;
					num8 = num9;
					vector3 = vector4;
					num10 = num11;
					quaternion = storyFlowRootMotionDelta.deltaRotation;
					goto IL_029c;
				case 11:
					reference2 = ref reference3;
					num4 = num5;
					vector = storyFlowRootMotionDelta.deltaPosition;
					goto IL_0262;
				case 13:
					StoryFlowRootMotionTimeSampler.BuildContexts((IReadOnlyList<StoryFlowRootMotionClipSnapshot>)(orderedClipSnapshots), (List<StoryFlowRootMotionTimeClipContext>)(contextBuffer));
					timePose2 = StoryFlowRootMotionTimeSampler.ResolveAt((IReadOnlyList<StoryFlowRootMotionTimeClipContext>)(contextBuffer), (contextBuffer.Count), (fromRootTime));
					timePose = StoryFlowRootMotionTimeSampler.ResolveAt((IReadOnlyList<StoryFlowRootMotionTimeClipContext>)(contextBuffer), (contextBuffer.Count), (toRootTime));
					storyFlowRootMotionDelta = StoryFlowRootMotionDeltaUtility.ComputeBranchLocalDelta((StoryFlowTransformState.PositionRotation((timePose2.position), (timePose2.rotation))), (StoryFlowTransformState.PositionRotation((timePose.position), (timePose.rotation))), (sourceInfo));
					num = ((!timePose2.hasAccumulatedPositionMotion) ? 7 : 12);
					break;
				case 9:
				{
					flag = (byte)num3 != 0;
					bool flag2 = flag3;
					if (!flag3)
					{
						num5 = (flag2 ? 1 : 0);
						reference3 = ref delta;
						num = 14;
					}
					else
					{
						num5 = (flag2 ? 1 : 0);
						reference3 = ref delta;
						num = 11;
					}
					break;
				}
				case 14:
					reference2 = ref reference3;
					num4 = num5;
					vector = Vector3.zero;
					goto IL_0262;
				case 15:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0234;
				case 6:
					num2 = (timePose.hasAccumulatedRotationMotion ? 1 : 0);
					goto IL_0234;
				case 4:
					{
						reference = new StoryFlowRootMotionDelta((byte)hasPosition != 0, deltaPosition, (byte)hasRotation != 0, deltaRotation, sourceInfo);
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0234:
					num3 = num2;
					num = 9;
					break;
					IL_0262:
					vector2 = vector;
					num7 = num4;
					reference4 = ref reference2;
					num = 2;
					break;
					IL_0226:
					num12 = num6;
					num = 3;
					break;
					IL_029c:
					deltaRotation = quaternion;
					hasRotation = num10;
					deltaPosition = vector3;
					hasPosition = num8;
					reference = ref reference5;
					num = 4;
					break;
				}
			}
		}

		private unsafe static void BuildContexts(IReadOnlyList<StoryFlowRootMotionClipSnapshot> orderedClipSnapshots, List<StoryFlowRootMotionTimeClipContext> results)
		{
			int num = 1;
			StoryFlowRootMotionClipSnapshot clipSnapshot = default;
			StoryFlowRootMotionSample anchorSample = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					TimePose timePose = StoryFlowRootMotionTimeSampler.ResolveAt((IReadOnlyList<StoryFlowRootMotionTimeClipContext>)(results), (results.Count), (clipSnapshot.startTime));
					bool isSampleable = ((StoryFlowRootMotionClipSnapshot*)((nint)(&clipSnapshot)))->TrySampleRootMotionAnchor(out *(StoryFlowRootMotionSample*)((UIntPtr)(&anchorSample)));
					results.Add(new StoryFlowRootMotionTimeClipContext(clipSnapshot, timePose.position, timePose.rotation, anchorSample, isSampleable));
					goto IL_008b;
				}
				case 2:
					if (num2 >= orderedClipSnapshots.Count)
					{
						return;
					}
					num = 4;
					continue;
				default:
					results.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 4:
					clipSnapshot = orderedClipSnapshots[num2];
					if (!(UnityEngine.Object)(clipSnapshot.rootMotionAsset) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_008b;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						break;
					}
					IL_008b:
					num = 0;
					continue;
				}
				num = 2;
			}
		}

		private unsafe static TimePose ResolveAt(IReadOnlyList<StoryFlowRootMotionTimeClipContext> contexts, int contextCount, float rootTime)
		{
			int num = 5;
			Vector3 vector4 = default;
			StoryFlowTransformState storyFlowTransformState = default;
			Vector3 vector2 = default;
			float num3 = default;
			StoryFlowRootMotionClipSnapshot clipSnapshot = default;
			float num4 = default;
			StoryFlowRootMotionWeightedBlend storyFlowRootMotionWeightedBlend = default;
			bool flag2 = default;
			Vector3 vector3 = default;
			bool flag4 = default;
			Quaternion quaternion2 = default;
			StoryFlowRootMotionTimeClipContext storyFlowRootMotionTimeClipContext = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample = default;
			StoryFlowTransformState storyFlowTransformState2 = default;
			int num2 = default;
			bool flag = default;
			bool flag3 = default;
			Vector3 position = default;
			Quaternion rotation = default;
			while (true)
			{
				Vector3 vector;
				Quaternion quaternion;
				switch (num)
				{
				case 1:
				{
					Vector3 vector5 = vector4;
					if (!storyFlowTransformState.hasRotation)
					{
						vector2 = vector5;
						num = 0;
					}
					else
					{
						vector2 = vector5;
						num = 13;
					}
					break;
				}
				case 4:
					num3 = Mathf.Clamp((rootTime - clipSnapshot.startTime), (1913848805), (clipSnapshot.length));
					num4 = ((StoryFlowRootMotionClipSnapshot*)((nint)(&clipSnapshot)))->EvaluateWeight((num3));
					if (!(num4 <= 1913848805))
					{
						num = 10;
						break;
					}
					goto IL_0142;
				case 7:
					storyFlowTransformState = ((StoryFlowRootMotionWeightedBlend*)((nint)(&storyFlowRootMotionWeightedBlend)))->Resolve();
					flag2 = StoryFlowRootMotionTimeSampler.TryResolveLatestHeldPosition((IReadOnlyList<StoryFlowRootMotionTimeClipContext>)(contexts), (contextCount), (rootTime), out *(Vector3*)((UIntPtr)(&vector3)));
					flag4 = StoryFlowRootMotionTimeSampler.TryResolveLatestHeldRotation((IReadOnlyList<StoryFlowRootMotionTimeClipContext>)(contexts), (contextCount), (rootTime), out *(Quaternion*)((UIntPtr)(&quaternion2)));
					vector4 = ((!storyFlowTransformState.hasPosition) ? vector3 : storyFlowTransformState.position);
					num = 1;
					break;
				case 10:
					if (StoryFlowRootMotionTimeSampler.TryResolveContextSample((storyFlowRootMotionTimeClipContext), (num3), out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample)), out *(StoryFlowTransformState*)((UIntPtr)(&storyFlowTransformState2))))
					{
						num = 12;
						break;
					}
					goto IL_0142;
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_004b;
				case 0:
					vector = vector2;
					quaternion = quaternion2;
					goto IL_0293;
				case 2:
					if (!(rootTime >= ((StoryFlowRootMotionClipSnapshot*)((nint)(&clipSnapshot)))->endTime))
					{
						num = 4;
						break;
					}
					goto IL_0142;
				case 9:
					storyFlowRootMotionTimeClipContext = contexts[num2];
					clipSnapshot = storyFlowRootMotionTimeClipContext.clipSnapshot;
					if (storyFlowRootMotionTimeClipContext.isSampleable)
					{
						num = 3;
						break;
					}
					goto IL_0142;
				case 12:
					((StoryFlowRootMotionWeightedBlend*)((nint)(&storyFlowRootMotionWeightedBlend)))->Accumulate(((storyFlowRootMotionSample.hasPosition ? ((byte)1) : ((byte)0))) != 0, ((storyFlowRootMotionSample.hasRotation ? ((byte)1) : ((byte)0))) != 0, (storyFlowTransformState2), (num4));
					flag |= storyFlowRootMotionSample.hasPosition;
					flag3 |= storyFlowRootMotionSample.hasRotation;
					goto IL_0142;
				case 8:
					num = ((num2 < contextCount) ? 9 : 7);
					break;
				case 3:
					if (!(rootTime < clipSnapshot.startTime))
					{
						num = 2;
						break;
					}
					goto IL_0142;
				case 13:
					vector = vector2;
					quaternion = storyFlowTransformState.rotation;
					goto IL_0293;
				default:
					storyFlowRootMotionWeightedBlend = StoryFlowRootMotionWeightedBlend.Create();
					flag = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004b;
				case 11:
					{
						return new TimePose(position, rotation, flag | flag2, flag3 | flag4);
					}
					IL_0142:
					num = 6;
					break;
					IL_0293:
					rotation = quaternion;
					position = vector;
					num = 11;
					break;
					IL_004b:
					num = 8;
					break;
				}
			}
		}

		private unsafe static bool TryResolveLatestHeldPosition(IReadOnlyList<StoryFlowRootMotionTimeClipContext> contexts, int contextCount, float rootTime, out Vector3 position)
		{
			int num = 5;
			StoryFlowTransformState storyFlowTransformState = default;
			StoryFlowRootMotionTimeClipContext storyFlowRootMotionTimeClipContext = default;
			int num2 = default;
			StoryFlowRootMotionClipSnapshot clipSnapshot = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					position = storyFlowTransformState.position;
					return (byte)(1) != 0;
				case 6:
					storyFlowRootMotionTimeClipContext = contexts[num2];
					clipSnapshot = storyFlowRootMotionTimeClipContext.clipSnapshot;
					if (storyFlowRootMotionTimeClipContext.isSampleable)
					{
						num = 0;
						break;
					}
					goto IL_0085;
				case 2:
					num = ((num2 >= 0) ? 6 : 7);
					break;
				case 0:
					if (!(rootTime < ((StoryFlowRootMotionClipSnapshot*)((nint)(&clipSnapshot)))->endTime))
					{
						num = 8;
						break;
					}
					goto IL_0085;
				case 1:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0091;
				default:
					position = Vector3.zero;
					num2 = contextCount - (1);
					goto IL_0091;
				case 8:
					if (StoryFlowRootMotionTimeSampler.TryResolveContextSample((storyFlowRootMotionTimeClipContext), (clipSnapshot.length), out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample)), out *(StoryFlowTransformState*)((UIntPtr)(&storyFlowTransformState))))
					{
						num = 4;
						break;
					}
					goto IL_0085;
				case 4:
					if (storyFlowRootMotionSample.hasPosition)
					{
						num = 3;
						break;
					}
					goto IL_0085;
				case 7:
					{
						return (byte)(0) != 0;
					}
					IL_0085:
					num = 1;
					break;
					IL_0091:
					num = 2;
					break;
				}
			}
		}

		private unsafe static bool TryResolveLatestHeldRotation(IReadOnlyList<StoryFlowRootMotionTimeClipContext> contexts, int contextCount, float rootTime, out Quaternion rotation)
		{
			int num = 2;
			StoryFlowRootMotionTimeClipContext storyFlowRootMotionTimeClipContext = default;
			StoryFlowRootMotionClipSnapshot clipSnapshot = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample = default;
			StoryFlowTransformState storyFlowTransformState = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (StoryFlowRootMotionTimeSampler.TryResolveContextSample((storyFlowRootMotionTimeClipContext), (clipSnapshot.length), out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample)), out *(StoryFlowTransformState*)((UIntPtr)(&storyFlowTransformState))))
					{
						num = 0;
						break;
					}
					goto IL_005f;
				case 1:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0068;
				default:
					rotation = Quaternion.identity;
					num2 = contextCount - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0068;
				case 6:
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 4 : 7);
					break;
				case 0:
					if (storyFlowRootMotionSample.hasRotation)
					{
						num = 3;
						break;
					}
					goto IL_005f;
				case 7:
					storyFlowRootMotionTimeClipContext = contexts[num2];
					clipSnapshot = storyFlowRootMotionTimeClipContext.clipSnapshot;
					if (storyFlowRootMotionTimeClipContext.isSampleable)
					{
						num = 5;
						break;
					}
					goto IL_005f;
				case 3:
					rotation = storyFlowTransformState.rotation;
					return (byte)(1) != 0;
				case 5:
					if (!(rootTime < ((StoryFlowRootMotionClipSnapshot*)((nint)(&clipSnapshot)))->endTime))
					{
						num = 8;
						break;
					}
					goto IL_005f;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0068:
					num = 6;
					break;
					IL_005f:
					num = 1;
					break;
				}
			}
		}

		private unsafe static bool TryResolveContextSample(StoryFlowRootMotionTimeClipContext context, float localTime, out StoryFlowRootMotionSample sample, out StoryFlowTransformState sampledState)
		{
						goto __obf_state_236_default;
			__obf_state_236_default:
				sample = default;
				sampledState = StoryFlowTransformState.Invalid;
				if (context.isSampleable)
				{
					goto __obf_state_236_0;
				}
				goto IL_001e;
			__obf_state_236_0:
				if (!((StoryFlowRootMotionClipSnapshot*)((nint)(&context.clipSnapshot)))->TrySampleRootMotion((localTime), out sample))
				{
					goto IL_001e;
				}
				goto __obf_state_236_3;
			__obf_state_236_1:
				return (byte)(0) != 0;
			__obf_state_236_3:
				{
					sampledState = StoryFlowRootMotionSampleResolver.ResolveFromAnchor((context.originPosition), (context.originRotation), (context.anchorSample), (sample));
					return sampledState.isValid;
				}
			IL_001e:
				goto __obf_state_236_1;


		}
	}
}
