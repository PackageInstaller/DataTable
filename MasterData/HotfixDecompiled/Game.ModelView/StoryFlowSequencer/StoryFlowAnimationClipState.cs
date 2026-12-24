namespace StoryFlowSequencer
{
	public readonly struct StoryFlowAnimationClipState : IStoryFlowClipIdentified
	{
		public readonly StoryFlowClipIdentity key;

		public readonly AnimationClip clip;

		public readonly float time;

		public readonly float weight;

		public readonly StoryFlowAnimationSampleClock sampleClock;

		public readonly float realtimeReferenceTime;

		public readonly float realtimeReferenceSourceTime;

		public readonly float realtimeLoopStartTime;

		public readonly float realtimeLoopDuration;

		public readonly float realtimeSourceLength;

		public readonly StoryFlowRealtimeLoopContinuityKey realtimeContinuityKey;

		public readonly bool mirror;

		public readonly bool useBodyBoneMask;

		public readonly bool requestsSwitchBlink;

		public StoryFlowClipIdentity clipIdentity => key;

		public StoryFlowAnimationClipState(StoryFlowClipIdentity key, AnimationClip clip, float time, float weight)
		{
			int num = 1;
			ref StoryFlowAnimationClipState reference3 = default;
			StoryFlowClipIdentity storyFlowClipIdentity3 = default;
			AnimationClip animationClip3 = default;
			float num11 = default;
			float num13 = default;
			int num15 = default;
			float num17 = default;
			float num19 = default;
			float num21 = default;
			float num23 = default;
			ref StoryFlowAnimationClipState reference = default;
			StoryFlowClipIdentity storyFlowClipIdentity = default;
			AnimationClip animationClip = default;
			float num2 = default;
			float num3 = default;
			int num4 = default;
			float num5 = default;
			float num6 = default;
			float num7 = default;
			float num8 = default;
			float num9 = default;
			while (true)
			{
				ref StoryFlowAnimationClipState reference2;
				StoryFlowClipIdentity storyFlowClipIdentity2;
				AnimationClip animationClip2;
				float num10;
				float num12;
				int num14;
				float num16;
				float num18;
				float num20;
				float num22;
				float num24;
				switch (num)
				{
				case 2:
					reference2 = ref reference3;
					storyFlowClipIdentity2 = storyFlowClipIdentity3;
					animationClip2 = animationClip3;
					num10 = num11;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = num19;
					num20 = num21;
					num22 = num23;
					num24 = 1913848805;
					goto IL_00d5;
				case 0:
					reference2 = ref reference3;
					storyFlowClipIdentity2 = storyFlowClipIdentity3;
					animationClip2 = animationClip3;
					num10 = num11;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = num19;
					num20 = num21;
					num22 = num23;
					num24 = ((AnimationClip)(clip)).length;
					goto IL_00d5;
				case 3:
					{
						reference = new StoryFlowAnimationClipState(storyFlowClipIdentity, animationClip, num2, num3, (StoryFlowAnimationSampleClock)num4, num5, num6, num7, num8, num9, default, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
						return;
					}
					IL_00d5:
					num9 = num24;
					num8 = num22;
					num7 = num20;
					num6 = num18;
					num5 = num16;
					num4 = num14;
					num3 = num12;
					num2 = num10;
					animationClip = animationClip2;
					storyFlowClipIdentity = storyFlowClipIdentity2;
					reference = ref reference2;
					num = 3;
					continue;
				}
				int num25 = ExprUtility.Multiply((-1691519837), (0));
				float num26 = 1913848805;
				float num27 = 1913848805;
				float num28 = 1913848805;
				if (!(UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
				{
					num23 = num28;
					num21 = num27;
					num19 = time;
					num17 = num26;
					num15 = num25;
					num13 = weight;
					num11 = time;
					animationClip3 = clip;
					storyFlowClipIdentity3 = key;
					reference3 = ref this;
					num = 2;
				}
				else
				{
					num23 = num28;
					num21 = num27;
					num19 = time;
					num17 = num26;
					num15 = num25;
					num13 = weight;
					num11 = time;
					animationClip3 = clip;
					storyFlowClipIdentity3 = key;
					reference3 = ref this;
					num = 0;
				}
			}
		}

		public StoryFlowAnimationClipState(StoryFlowClipIdentity key, AnimationClip clip, float time, float weight, StoryFlowAnimationSampleClock sampleClock, float realtimeReferenceTime, float realtimeReferenceSourceTime, float realtimeLoopStartTime, float realtimeLoopDuration, float realtimeSourceLength, StoryFlowRealtimeLoopContinuityKey realtimeContinuityKey = default(StoryFlowRealtimeLoopContinuityKey), bool mirror = false, bool useBodyBoneMask = false, bool requestsSwitchBlink = false)
		{
			this.key = key;
			this.clip = clip;
			this.time = time;
			this.weight = weight;
			this.sampleClock = sampleClock;
			this.realtimeReferenceTime = realtimeReferenceTime;
			this.realtimeReferenceSourceTime = realtimeReferenceSourceTime;
			this.realtimeLoopStartTime = realtimeLoopStartTime;
			this.realtimeLoopDuration = realtimeLoopDuration;
			this.realtimeSourceLength = realtimeSourceLength;
			this.realtimeContinuityKey = realtimeContinuityKey;
			this.mirror = mirror;
			this.useBodyBoneMask = useBodyBoneMask;
			this.requestsSwitchBlink = requestsSwitchBlink;
		}

		public StoryFlowAnimationClipState WithTime(float resolvedTime)
		{
			return new StoryFlowAnimationClipState(key, clip, resolvedTime, weight, sampleClock, realtimeReferenceTime, realtimeReferenceSourceTime, realtimeLoopStartTime, realtimeLoopDuration, realtimeSourceLength, realtimeContinuityKey, mirror, useBodyBoneMask, requestsSwitchBlink);
		}

		public StoryFlowAnimationClipState WithRealtimeLoopReference(float referenceTime, float referenceSourceTime)
		{
			return new StoryFlowAnimationClipState(key, clip, time, weight, sampleClock, referenceTime, referenceSourceTime, realtimeLoopStartTime, realtimeLoopDuration, realtimeSourceLength, realtimeContinuityKey, mirror, useBodyBoneMask, requestsSwitchBlink);
		}

		public StoryFlowAnimationClipState WithClipOptions(bool mirrorEnabled, bool bodyBoneMaskEnabled, bool switchBlinkRequested)
		{
			return new StoryFlowAnimationClipState(key, clip, time, weight, sampleClock, realtimeReferenceTime, realtimeReferenceSourceTime, realtimeLoopStartTime, realtimeLoopDuration, realtimeSourceLength, realtimeContinuityKey, mirrorEnabled, bodyBoneMaskEnabled, switchBlinkRequested);
		}
	}
}
