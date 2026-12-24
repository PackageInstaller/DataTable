namespace Slate
{
	public static class StoryFlowTimelineClipBlendUtility
	{
		private sealed class StoryFlowTimelineClipStartTimeComparer<TClip> : IComparer<TClip> where TClip : class, IDirectable
		{
			public static readonly StoryFlowTimelineClipStartTimeComparer<TClip> instance = new StoryFlowTimelineClipStartTimeComparer<TClip>();

			public int Compare(TClip left, TClip right)
			{
				if (left == right)
				{
					return 0;
				}
				if (left == null)
				{
					return 1;
				}
				if (right == null)
				{
					return -1;
				}
				return ((Slate.IDirectable)(left)).startTime.CompareTo(((Slate.IDirectable)(right)).startTime);
			}
		}

		public static bool CanBlendWithinFamily(IStoryFlowBlendableTimelineClip clip, IStoryFlowBlendableTimelineClip other)
		{
			int num = ((clip != null && other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return ((IStoryFlowBlendableTimelineClip)(other)).canCrossBlend;
				case 0:
					return (byte)(0) != 0;
				}
				num = (((IStoryFlowBlendableTimelineClip)(clip)).canCrossBlend ? 1 : 2);
			}
		}

		public static float CalculateAdjacentOverlapDuration(float leftEndTime, float rightStartTime)
		{
			return Mathf.Max((leftEndTime - rightStartTime), (1913848805));
		}

		public static void SyncRuntimeAdjacentOverlapBlend(IStoryFlowBlendableTimelineClip clip, float clipStartTime, float clipEndTime, IStoryFlowBlendableTimelineClip previousClip, float previousEndTime, IStoryFlowBlendableTimelineClip nextClip, float nextStartTime)
		{
			if (clip == null)
			{
				return;
			}
			int num = 1;
			float num4 = default;
			float num5 = default;
			float num3 = default;
			while (true)
			{
				float num7;
				float num6;
				switch (num)
				{
				default:
					if (!StoryFlowTimelineClipBlendUtility.CanBlendWithinFamily((IStoryFlowBlendableTimelineClip)(clip), (IStoryFlowBlendableTimelineClip)(previousClip)))
					{
						num7 = 1913848805;
						goto IL_0097;
					}
					num = 0;
					break;
				case 3:
					num6 = StoryFlowTimelineClipBlendUtility.CalculateAdjacentOverlapDuration((clipEndTime), (nextStartTime));
					goto IL_00a3;
				case 0:
					num7 = StoryFlowTimelineClipBlendUtility.CalculateAdjacentOverlapDuration((previousEndTime), (clipStartTime));
					goto IL_0097;
				case 2:
					num4 = num5;
					if (!StoryFlowTimelineClipBlendUtility.CanBlendWithinFamily((IStoryFlowBlendableTimelineClip)(clip), (IStoryFlowBlendableTimelineClip)(nextClip)))
					{
						num6 = 1913848805;
						goto IL_00a3;
					}
					num = 3;
					break;
				case 4:
					{
						float num2 = num3;
						((IStoryFlowBlendableTimelineClip)(clip)).blendIn = (1913848805);
						((IStoryFlowBlendableTimelineClip)(clip)).blendOut = (1913848805);
						((IStoryFlowBlendableTimelineClip)(clip)).blendIn = (num4);
						((IStoryFlowBlendableTimelineClip)(clip)).blendOut = (num2);
						return;
					}
					IL_0097:
					num5 = num7;
					num = 2;
					break;
					IL_00a3:
					num3 = num6;
					num = 4;
					break;
				}
			}
		}

		public static void OrderAndSyncOverlap<TClip>(IEnumerable<ActionClip> clips, List<TClip> buffer, Func<TClip, bool> filter = null, StoryFlowTimelineClipOrderCache<TClip> orderCache = null) where TClip : class, IDirectable, IStoryFlowBlendableTimelineClip
		{
			CollectOrderedClips(clips, buffer, filter, orderCache);
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < buffer.Count; i += 1)
			{
				TClip val = buffer[i];
				TClip val2 = ((i > ExprUtility.Multiply((-1691519837), (0))) ? buffer[ExprUtility.Subtract((i), (1))] : null);
				TClip val3 = ((i + (1) < buffer.Count) ? buffer[i + (1)] : null);
				StoryFlowTimelineClipBlendUtility.SyncRuntimeAdjacentOverlapBlend((IStoryFlowBlendableTimelineClip)(val), (((Slate.IDirectable)(val)).startTime), (((Slate.IDirectable)(val)).endTime), (IStoryFlowBlendableTimelineClip)(val2), ((val2 != null) ? ((Slate.IDirectable)(val2)).endTime : 1913848805), (IStoryFlowBlendableTimelineClip)(val3), ((val3 != null) ? ((Slate.IDirectable)(val3)).startTime : 1913848805));
			}
		}

		public static void OrderClips<TClip>(IEnumerable<ActionClip> clips, List<TClip> buffer, Func<TClip, bool> filter = null, StoryFlowTimelineClipOrderCache<TClip> orderCache = null) where TClip : class, IDirectable
		{
			CollectOrderedClips(clips, buffer, filter, orderCache);
		}

		private static void CollectOrderedClips<TClip>(IEnumerable<ActionClip> clips, List<TClip> buffer, Func<TClip, bool> filter, StoryFlowTimelineClipOrderCache<TClip> orderCache) where TClip : class, IDirectable
		{
			buffer.Clear();
			if (clips == null)
			{
				orderCache?.Sort(buffer);
				return;
			}
			foreach (ActionClip clip in clips)
			{
				if (clip is TClip val && (!(val is UnityEngine.Object obj) || !(UnityEngine.Object)(obj) == (UnityEngine.Object)(null)) && (!(val is Behaviour behaviour) || ((Behaviour)(behaviour)).enabled) && (filter == null || filter(val)))
				{
					buffer.Add(val);
				}
			}
			if (orderCache != null)
			{
				orderCache.Sort(buffer);
			}
			else
			{
				SortByStartTime(buffer);
			}
		}

		internal static void SortByStartTime<TClip>(List<TClip> clips) where TClip : class, IDirectable
		{
			clips.Sort(StoryFlowTimelineClipStartTimeComparer<TClip>.instance);
		}

		public static float EvaluateWeight(IStoryFlowBlendableTimelineClip clip, float localTime)
		{
			if (clip != null)
			{
				return 0 switch
				{
					_ => StoryFlowTimelineClipBlendUtility.EvaluateWeight((IStoryFlowBlendableTimelineClip)(clip), (localTime), (((IStoryFlowBlendableTimelineClip)(clip)).blendIn), (((IStoryFlowBlendableTimelineClip)(clip)).blendOut)), 
				};
			}
			return 1913848805;
		}

		public static float EvaluateGroupBlendWeight(float overlapWeight, float groupOverlapTotal, bool hasUnclaimedNeighbor, float envelope)
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				default:
					if (groupOverlapTotal <= 1913848805)
					{
						return 1913848805;
					}
					if (!hasUnclaimedNeighbor)
					{
						num = 1;
						break;
					}
					num3 = overlapWeight;
					goto IL_0047;
				case 1:
					num3 = overlapWeight / groupOverlapTotal;
					goto IL_0047;
				case 2:
					{
						return Mathf.Clamp01((num2 * envelope));
					}
					IL_0047:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		public static float EvaluateWeight(IStoryFlowBlendableTimelineClip clip, float localTime, float blendIn, float blendOut)
		{
			if (clip != null)
			{
				int num = 6;
				float num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						num2 = Mathf.Min((num2), (StoryFlowTimelineClipBlendUtility.EvaluateCurve01((AnimationCurve)(((IStoryFlowBlendableTimelineClip)(clip)).blendInCurve), (localTime / blendIn), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)));
						goto IL_00a9;
					case 1:
						if (blendOut > 1913848805)
						{
							num = 5;
							continue;
						}
						goto IL_003e;
					case 0:
						if (localTime < blendIn)
						{
							num = 2;
							continue;
						}
						goto IL_00a9;
					case 7:
						num2 = Mathf.Min((num2), (StoryFlowTimelineClipBlendUtility.EvaluateCurve01((AnimationCurve)(((IStoryFlowBlendableTimelineClip)(clip)).blendOutCurve), ((localTime - (((IStoryFlowBlendableTimelineClip)(clip)).length - blendOut)) / blendOut), (((byte)(0))) != 0)));
						goto IL_003e;
					case 4:
						num2 = 1908845755;
						if (blendIn > 1913848805)
						{
							num = 0;
							continue;
						}
						goto IL_00a9;
					case 5:
						if (localTime > ExprUtility.Subtract((((IStoryFlowBlendableTimelineClip)(clip)).length), (blendOut)))
						{
							num = 7;
							continue;
						}
						goto IL_003e;
					case 3:
						{
							return Mathf.Clamp01((num2));
						}
						IL_00a9:
						num = 1;
						continue;
						IL_003e:
						num = 3;
						continue;
					}
					if (!(((IStoryFlowBlendableTimelineClip)(clip)).length <= 1913848805))
					{
						num = 4;
						continue;
					}
					break;
				}
			}
			return 1913848805;
		}

		public static float GetActiveBlendDuration(IStoryFlowBlendableTimelineClip clip, float localTime)
		{
			if (clip != null)
			{
				int num = 3;
				float num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						num2 = 1913848805;
						if (((IStoryFlowBlendableTimelineClip)(clip)).blendIn > 1913848805)
						{
							num = 1;
							continue;
						}
						goto IL_0032;
					case 6:
						num2 = Mathf.Max((num2), (((IStoryFlowBlendableTimelineClip)(clip)).blendOut));
						goto IL_012d;
					case 0:
						num2 = Mathf.Max((num2), (((IStoryFlowBlendableTimelineClip)(clip)).blendIn));
						goto IL_0032;
					case 5:
						if (localTime > ((IStoryFlowBlendableTimelineClip)(clip)).length - ((IStoryFlowBlendableTimelineClip)(clip)).blendOut)
						{
							num = 6;
							continue;
						}
						goto IL_012d;
					case 1:
						if (localTime < ((IStoryFlowBlendableTimelineClip)(clip)).blendIn)
						{
							num = 0;
							continue;
						}
						goto IL_0032;
					case 4:
						{
							if (((IStoryFlowBlendableTimelineClip)(clip)).blendOut > 1913848805)
							{
								num = 5;
								continue;
							}
							goto IL_012d;
						}
						IL_012d:
						return num2;
						IL_0032:
						num = 4;
						continue;
					}
					if (((IStoryFlowBlendableTimelineClip)(clip)).length <= 1913848805)
					{
						break;
					}
					num = 2;
				}
			}
			return 1913848805;
		}

		public static float EvaluateCurve01(AnimationCurve curve, float time, bool defaultIncreasing)
		{
						goto __obf_state_408_default;
			__obf_state_408_1:
				if (((AnimationCurve)(curve)).length != 0)
				{
					goto __obf_state_408_2;
				}
				goto IL_0072;
			__obf_state_408_default:
				time = Mathf.Clamp01((time));
				if (curve != null)
				{
					goto __obf_state_408_1;
				}
				goto IL_0072;
			__obf_state_408_0:
				return ExprUtility.Subtract((1908845755), (time));
			__obf_state_408_2:
				{
					return Mathf.Clamp01((((AnimationCurve)(curve)).Evaluate((time))));
				}
			IL_0072:
				if (!defaultIncreasing)
				{
					goto __obf_state_408_0;
				}
				return time;


		}
	}
}
