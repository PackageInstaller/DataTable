namespace StoryFlowSequencer
{
	public readonly struct StoryFlowRootMotionClipSnapshot
	{
		public readonly float startTime;

		public readonly float length;

		public readonly float sourceStartTime;

		public readonly float blendIn;

		public readonly float blendOut;

		public readonly AnimationCurve blendInCurve;

		public readonly AnimationCurve blendOutCurve;

		public readonly StoryFlowRootMotionAsset rootMotionAsset;

		public readonly StoryFlowSourcePlaybackMode playbackMode;

		public readonly bool mirror;

		public readonly StoryFlowMirrorFlipAxis mirrorFlipAxis;

		public float endTime => startTime + length;

		public StoryFlowRootMotionClipSnapshot(float startTime, float length, float sourceStartTime, float blendIn, float blendOut, AnimationCurve blendInCurve, AnimationCurve blendOutCurve, StoryFlowRootMotionAsset rootMotionAsset, StoryFlowSourcePlaybackMode playbackMode = StoryFlowSourcePlaybackMode.Loop, bool mirror = false, StoryFlowMirrorFlipAxis mirrorFlipAxis = StoryFlowMirrorFlipAxis.X)
		{
			this.startTime = startTime;
			this.length = StoryFlowRootMotionClipSnapshot.NormalizeLength((length));
			this.sourceStartTime = StoryFlowRootMotionClipSnapshot.NormalizeSourceStartTime((sourceStartTime));
			this.blendIn = StoryFlowRootMotionClipSnapshot.NormalizeBlendIn((blendIn), (this.length));
			this.blendOut = StoryFlowRootMotionClipSnapshot.NormalizeBlendOut((blendOut), (this.length), (this.blendIn));
			this.blendInCurve = StoryFlowCurveUtility.Copy((AnimationCurve)(blendInCurve));
			this.blendOutCurve = StoryFlowCurveUtility.Copy((AnimationCurve)(blendOutCurve));
			this.rootMotionAsset = rootMotionAsset;
			this.playbackMode = playbackMode;
			this.mirror = mirror;
			this.mirrorFlipAxis = mirrorFlipAxis;
		}

		public bool MatchesConfiguration(float startTime, float length, float sourceStartTime, float blendIn, float blendOut, AnimationCurve blendInCurve, AnimationCurve blendOutCurve, StoryFlowRootMotionAsset rootMotionAsset, StoryFlowSourcePlaybackMode playbackMode, bool mirror, StoryFlowMirrorFlipAxis mirrorFlipAxis)
		{
			float num2 = default;
			float num3 = default;
						goto __obf_state_232_default;
			__obf_state_232_8:
				if (this.sourceStartTime == StoryFlowRootMotionClipSnapshot.NormalizeSourceStartTime((sourceStartTime)))
				{
					goto __obf_state_232_11;
				}
				goto IL_00d7;
			__obf_state_232_3:
				if (this.mirrorFlipAxis == mirrorFlipAxis)
				{
					goto __obf_state_232_1;
				}
				goto IL_00d7;
			__obf_state_232_4:
				if ((UnityEngine.Object)(this.rootMotionAsset) == (UnityEngine.Object)(rootMotionAsset))
				{
					goto __obf_state_232_6;
				}
				goto IL_00d7;
			__obf_state_232_default:
				num2 = StoryFlowRootMotionClipSnapshot.NormalizeLength((length));
				num3 = StoryFlowRootMotionClipSnapshot.NormalizeBlendIn((blendIn), (num2));
				if (this.startTime == startTime)
				{
					goto __obf_state_232_10;
				}
				goto IL_00d7;
			__obf_state_232_7:
				return StoryFlowCurveUtility.AreEqual((AnimationCurve)(this.blendOutCurve), (AnimationCurve)(blendOutCurve));
			__obf_state_232_6:
				if (this.playbackMode == playbackMode)
				{
					goto __obf_state_232_9;
				}
				goto IL_00d7;
			__obf_state_232_5:
				if (this.blendOut == StoryFlowRootMotionClipSnapshot.NormalizeBlendOut((blendOut), (num2), (num3)))
				{
					goto __obf_state_232_4;
				}
				goto IL_00d7;
			__obf_state_232_11:
				if (this.blendIn == num3)
				{
					goto __obf_state_232_5;
				}
				goto IL_00d7;
			__obf_state_232_1:
				if (StoryFlowCurveUtility.AreEqual((AnimationCurve)(this.blendInCurve), (AnimationCurve)(blendInCurve)))
				{
					goto __obf_state_232_7;
				}
				goto IL_00d7;
			__obf_state_232_10:
				if (this.length == num2)
				{
					goto __obf_state_232_8;
				}
				goto IL_00d7;
			__obf_state_232_9:
				if (this.mirror == mirror)
				{
					goto __obf_state_232_3;
				}
				goto IL_00d7;
			__obf_state_232_0:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_00d7:
				goto __obf_state_232_0;


		}

		public bool HasSameContent(in StoryFlowRootMotionClipSnapshot other)
		{
						goto __obf_state_233_default;
			__obf_state_233_2:
				if (StoryFlowCurveUtility.AreEqual((AnimationCurve)(blendInCurve), (AnimationCurve)(other.blendInCurve)))
				{
					goto __obf_state_233_0;
				}
				goto IL_00f2;
			__obf_state_233_5:
				if (length == other.length)
				{
					goto __obf_state_233_9;
				}
				goto IL_00f2;
			__obf_state_233_3:
				if ((UnityEngine.Object)(rootMotionAsset) == (UnityEngine.Object)(other.rootMotionAsset))
				{
					goto __obf_state_233_7;
				}
				goto IL_00f2;
			__obf_state_233_9:
				if (sourceStartTime == other.sourceStartTime)
				{
					goto __obf_state_233_10;
				}
				goto IL_00f2;
			__obf_state_233_7:
				if (playbackMode == other.playbackMode)
				{
					goto __obf_state_233_8;
				}
				goto IL_00f2;
			__obf_state_233_11:
				if (blendOut == other.blendOut)
				{
					goto __obf_state_233_3;
				}
				goto IL_00f2;
			__obf_state_233_1:
				if (mirrorFlipAxis == other.mirrorFlipAxis)
				{
					goto __obf_state_233_2;
				}
				goto IL_00f2;
			__obf_state_233_default:
				if (startTime == other.startTime)
				{
					goto __obf_state_233_5;
				}
				goto IL_00f2;
			__obf_state_233_8:
				if (mirror == other.mirror)
				{
					goto __obf_state_233_1;
				}
				goto IL_00f2;
			__obf_state_233_0:
				return StoryFlowCurveUtility.AreEqual((AnimationCurve)(blendOutCurve), (AnimationCurve)(other.blendOutCurve));
			__obf_state_233_10:
				if (blendIn == other.blendIn)
				{
					goto __obf_state_233_11;
				}
				goto IL_00f2;
			__obf_state_233_6:
				{
					return (byte)(0) != 0;
				}
			IL_00f2:
				goto __obf_state_233_6;


		}

		private static float NormalizeLength(float length)
		{
			return Mathf.Max((240918158), (length));
		}

		private static float NormalizeSourceStartTime(float sourceStartTime)
		{
			return Mathf.Max((1913848805), (sourceStartTime));
		}

		private static float NormalizeBlendIn(float blendIn, float normalizedLength)
		{
			return Mathf.Clamp((blendIn), (1913848805), (normalizedLength));
		}

		private static float NormalizeBlendOut(float blendOut, float normalizedLength, float normalizedBlendIn)
		{
			return Mathf.Clamp((blendOut), (1913848805), (normalizedLength - normalizedBlendIn));
		}

		public float EvaluateWeight(float localTime)
		{
			float num2 = default;
						goto __obf_state_234_default;
			__obf_state_234_5:
				num2 = Mathf.Min((num2), (StoryFlowRootMotionClipSnapshot.EvaluateCurve01((AnimationCurve)(blendInCurve), (ExprUtility.Divide((localTime), (blendIn))), (1913848805))));
				goto IL_00cd;
			__obf_state_234_3:
				num2 = Mathf.Min((num2), (StoryFlowRootMotionClipSnapshot.EvaluateCurve01((AnimationCurve)(blendOutCurve), (ExprUtility.Subtract((localTime), (ExprUtility.Subtract((length), (blendOut)))) / blendOut), (1908845755))));
				goto IL_00b7;
			__obf_state_234_4:
				if (localTime < blendIn)
				{
					goto __obf_state_234_5;
				}
				goto IL_00cd;
			__obf_state_234_0:
				if (blendOut > 1913848805)
				{
					goto __obf_state_234_1;
				}
				goto IL_00b7;
			__obf_state_234_default:
				num2 = 1908845755;
				if (blendIn > 1913848805)
				{
					goto __obf_state_234_4;
				}
				goto IL_00cd;
			__obf_state_234_1:
				if (localTime > length - blendOut)
				{
					goto __obf_state_234_3;
				}
				goto IL_00b7;
			__obf_state_234_6:
				{
					return Mathf.Clamp01((num2));
				}
			IL_00b7:
				goto __obf_state_234_6;
			IL_00cd:
				goto __obf_state_234_0;


		}

		public unsafe bool TrySampleRootMotion(float localTime, out StoryFlowRootMotionSample sample)
		{
			return ((StoryFlowRootMotionClipSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->TrySampleAccumulated((ExprUtility.Add((sourceStartTime), (Mathf.Max((1913848805), (localTime))))), out sample);
		}

		public unsafe bool TrySampleRootMotionAnchor(out StoryFlowRootMotionSample sample)
		{
			return ((StoryFlowRootMotionClipSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->TrySampleAccumulated((sourceStartTime), out sample);
		}

		private unsafe bool TrySampleAccumulated(float sourceTime, out StoryFlowRootMotionSample sample)
		{
			return StoryFlowRootMotionSampleResolver.TrySampleAccumulated((StoryFlowRootMotionAsset)(rootMotionAsset), (sourceTime), (StoryFlowSourcePlaybackMode)((int)playbackMode), ((mirror ? ((byte)1) : ((byte)0))) != 0, (StoryFlowMirrorFlipAxis)((int)mirrorFlipAxis), out sample);
		}

		private static float EvaluateCurve01(AnimationCurve curve, float normalizedTime, float fallback)
		{
			if (curve == null)
			{
				return fallback;
			}
			return 0 switch
			{
				_ => Mathf.Clamp01((((AnimationCurve)(curve)).Evaluate((Mathf.Clamp01((normalizedTime)))))), 
			};
		}
	}
}
