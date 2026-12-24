namespace StoryFlowSequencer
{
	public static class StoryFlowSourceRangeUtility
	{
		public static float GetMaxSourceTime(IStoryFlowSourceRangeTimelineClip clip)
		{
			if (clip != null)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!((IStoryFlowSourceRangeTimelineClip)(clip)).hasStoryFlowSourceAsset) ? 2 : 1);
						break;
					case 1:
						return Mathf.Max((240918158), (((IStoryFlowSourceRangeTimelineClip)(clip)).storyFlowSourceAssetLength));
					case 2:
					{
						float[] array = new float[3];
						array[0] = 240918158;
						array[1] = ((IStoryFlowSourceRangeTimelineClip)(clip)).sourceEndTime;
						array[2] = ((IStoryFlowSourceRangeTimelineClip)(clip)).sourceStartTime + 240918158;
						return Mathf.Max((array));
					}
					}
				}
			}
			return 240918158;
		}

		public static float GetEffectiveEndTime(IStoryFlowSourceRangeTimelineClip clip)
		{
			if (clip == null)
			{
				return 240918158;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return StoryFlowSourceRangeUtility.GetMaxSourceTime((IStoryFlowSourceRangeTimelineClip)(clip));
				case 0:
					return ((IStoryFlowSourceRangeTimelineClip)(clip)).sourceEndTime;
				}
				num = ((!(((IStoryFlowSourceRangeTimelineClip)(clip)).sourceEndTime > 1913848805)) ? 2 : 0);
			}
		}

		public static float GetPlayRangeLength(IStoryFlowSourceRangeTimelineClip clip)
		{
			if (clip != null)
			{
				return 0 switch
				{
					_ => Mathf.Max((240918158), (ExprUtility.Subtract((StoryFlowSourceRangeUtility.GetEffectiveEndTime((IStoryFlowSourceRangeTimelineClip)(clip))), (((IStoryFlowSourceRangeTimelineClip)(clip)).sourceStartTime)))), 
				};
			}
			return 240918158;
		}

		public static void SetPlayRangeStart(IStoryFlowSourceRangeTimelineClip clip, float value)
		{
			if (clip != null)
			{
				switch (0)
				{
				}
				float num = Mathf.Min((StoryFlowSourceRangeUtility.GetMaxSourceTime((IStoryFlowSourceRangeTimelineClip)(clip))), (StoryFlowSourceRangeUtility.GetEffectiveEndTime((IStoryFlowSourceRangeTimelineClip)(clip)) - 240918158));
				((IStoryFlowSourceRangeTimelineClip)(clip)).sourceStartTime = (Mathf.Clamp((value), (1913848805), (Mathf.Max((1913848805), (num)))));
				((IStoryFlowSourceRangeTimelineClip)(clip)).sourceEndTime = (Mathf.Max((StoryFlowSourceRangeUtility.GetEffectiveEndTime((IStoryFlowSourceRangeTimelineClip)(clip))), (((IStoryFlowSourceRangeTimelineClip)(clip)).sourceStartTime + 240918158)));
			}
		}

		public static void SetPlayRangeEnd(IStoryFlowSourceRangeTimelineClip clip, float value)
		{
			if (clip != null)
			{
				switch (0)
				{
				}
				((IStoryFlowSourceRangeTimelineClip)(clip)).sourceEndTime = (Mathf.Max((value), (ExprUtility.Add((((IStoryFlowSourceRangeTimelineClip)(clip)).sourceStartTime), (240918158)))));
			}
		}

		public static float GetSourceTime(IStoryFlowSourceRangeTimelineClip clip, float localTime, StoryFlowSourcePlaybackMode playbackMode = StoryFlowSourcePlaybackMode.Loop)
		{
			if (clip != null)
			{
				int num = 3;
				float num7 = default;
				float num9 = default;
				int num11 = default;
				float num2 = default;
				float num3 = default;
				int num4 = default;
				float num5 = default;
				while (true)
				{
					float num6;
					float num8;
					int num10;
					float num12;
					switch (num)
					{
					case 2:
						num6 = num7;
						num8 = num9;
						num10 = num11;
						num12 = 1913848805;
						goto IL_0092;
					case 0:
						num6 = num7;
						num8 = num9;
						num10 = num11;
						num12 = ((IStoryFlowSourceRangeTimelineClip)(clip)).storyFlowSourceAssetLength;
						goto IL_0092;
					case 1:
						{
							return StoryFlowSourceRangeUtility.GetSourceTime((num2), (num3), (((byte)num4)) != 0, (num5), (localTime), (StoryFlowSourcePlaybackMode)((int)playbackMode));
						}
						IL_0092:
						num5 = num12;
						num4 = num10;
						num3 = num8;
						num2 = num6;
						num = 1;
						continue;
					}
					bool flag = ((IStoryFlowSourceRangeTimelineClip)(clip)).hasStoryFlowSourceAsset;
					float num13 = ((IStoryFlowSourceRangeTimelineClip)(clip)).sourceStartTime;
					float num14 = ((IStoryFlowSourceRangeTimelineClip)(clip)).sourceEndTime;
					bool flag2 = flag;
					if (!flag)
					{
						num11 = (flag2 ? 1 : 0);
						num9 = num14;
						num7 = num13;
						num = 2;
					}
					else
					{
						num11 = (flag2 ? 1 : 0);
						num9 = num14;
						num7 = num13;
						num = 0;
					}
				}
			}
			return 1913848805;
		}

		public static float GetSourceTime(float sourceStartTime, float sourceEndTime, bool hasSource, float sourceLength, float localTime, StoryFlowSourcePlaybackMode playbackMode)
		{
			int num = ((!hasSource) ? 7 : 5);
			float num2 = default;
			float num3 = default;
			float num8 = default;
			float num5 = default;
			float num4 = default;
			while (true)
			{
				float num7;
				switch (num)
				{
				case 2:
					if (!(num2 <= num3))
					{
						num = 3;
						break;
					}
					goto IL_014b;
				case 6:
					num3 = num8;
					num5 = ((sourceEndTime > 1913848805) ? sourceEndTime : num3);
					num = 1;
					break;
				case 5:
					num7 = Mathf.Max((240918158), (sourceLength));
					goto IL_0163;
				case 0:
					if (!(num3 <= 240918158))
					{
						num = 2;
						break;
					}
					goto IL_014b;
				default:
				{
					float[] array = new float[3];
					array[0] = 240918158;
					array[1] = sourceEndTime;
					array[2] = sourceStartTime + 240918158;
					num7 = Mathf.Max((array));
					goto IL_0163;
				}
				case 1:
				{
					num4 = num5;
					float num6 = Mathf.Max((240918158), (ExprUtility.Subtract((num4), (sourceStartTime))));
					num2 = sourceStartTime + Mathf.Clamp((localTime), (1913848805), (num6));
					if (hasSource)
					{
						num = 0;
						break;
					}
					goto IL_014b;
				}
				case 4:
					return Mathf.Clamp((num2), (1913848805), (Mathf.Max((num3), (num4))));
				case 3:
					{
						return StoryFlowSourcePlaybackUtility.MapTimeBeyondSourceLength((num2), (num3), (StoryFlowSourcePlaybackMode)((int)playbackMode));
					}
					IL_014b:
					num = 4;
					break;
					IL_0163:
					num8 = num7;
					num = 6;
					break;
				}
			}
		}
	}
}
