namespace StoryFlowSys
{
	[ExecuteAlways]
	public class ReactiveAnimTransUnit
	{
		private bool lockInAnimA;

		private bool lockInAnimB;

		public AnimationClip animAClip { get; private set; }

		public AnimationClip animAAdditiveAnimClip { get; private set; }

		public AnimationClip animBClip { get; private set; }

		public AnimationClip animBAdditiveAnimClip { get; private set; }

		public List<BodyAnimEventItem> animAEvents { get; private set; }

		public List<BodyAnimEventItem> animBEvents { get; private set; }

		public float animABTransWeight { get; private set; }

		public float animAStaticTransWeight { get; private set; }

		public float animBStaticTransWeight { get; private set; }

		public bool inAnimA { get; private set; }

		public bool inAnimB { get; private set; }

		public bool transA2B { get; private set; }

		public float animASustainTime { get; private set; }

		public float animBSustainTime { get; private set; }

		public float animAStartTime { get; private set; }

		public float animBStartTime { get; private set; }

		public float animAEndTime { get; private set; }

		public float animBEndTime { get; private set; }

		public BlendType transABBlendType { get; private set; }

		public BlendType transStaticBlendType { get; private set; }

		public AnimationCurve transABCustomCurve { get; private set; }

		public AnimationCurve transStaticCustomCurve { get; private set; }

		public float transStaticFullTime { get; private set; }

		public float transABFullTime { get; private set; }

		public bool AnimAMirror { get; private set; }

		public bool AnimBMirror { get; private set; }

		public bool AnimALoop { get; private set; }

		public bool AnimBLoop { get; private set; }

		public PlayingMode playingMode { get; private set; }

		public float animAStartNormalizedTime { get; private set; }

		public float animBStartNormalizedTime { get; private set; }

		public float animAEndNormalizedTime { get; private set; }

		public float animBEndNormalizedTime { get; private set; }

		public float weightA { get; private set; }

		public float weightB { get; private set; }

		public float weightLerpAB { get; private set; }

		public void InitTransUnit(PerformConfigMeta initPerformConfig)
		{
			((ReactiveAnimTransUnit)(this)).LoadAnimA((PerformConfigMeta)(initPerformConfig));
			((ReactiveAnimTransUnit)(this)).transA2B = ((0)) != 0;
			((ReactiveAnimTransUnit)(this)).inAnimA = ((1)) != 0;
			((ReactiveAnimTransUnit)(this)).inAnimB = ((0)) != 0;
			((ReactiveAnimTransUnit)(this)).animASustainTime = (((ReactiveAnimTransUnit)(this)).transABFullTime);
			((ReactiveAnimTransUnit)(this)).animBSustainTime = (0f);
			((ReactiveAnimTransUnit)(this)).UpdateGraphBlendWeight();
		}

		public void ResetTransUnit()
		{
			if (((ReactiveAnimTransUnit)(this)).transA2B)
			{
				((ReactiveAnimTransUnit)(this)).inAnimA = ((0)) != 0;
				((ReactiveAnimTransUnit)(this)).inAnimB = ((1)) != 0;
				((ReactiveAnimTransUnit)(this)).animBSustainTime = (Mathf.Max((((ReactiveAnimTransUnit)(this)).animBSustainTime), (((ReactiveAnimTransUnit)(this)).transABFullTime)));
				((ReactiveAnimTransUnit)(this)).animASustainTime = (0f);
			}
			else
			{
				((ReactiveAnimTransUnit)(this)).inAnimA = ((1)) != 0;
				((ReactiveAnimTransUnit)(this)).inAnimB = ((0)) != 0;
				((ReactiveAnimTransUnit)(this)).animASustainTime = (Mathf.Max((((ReactiveAnimTransUnit)(this)).animASustainTime), (((ReactiveAnimTransUnit)(this)).transABFullTime)));
				((ReactiveAnimTransUnit)(this)).animBSustainTime = (0f);
			}
			lockInAnimA = false;
			lockInAnimB = false;
			((ReactiveAnimTransUnit)(this)).UpdateGraphBlendWeight();
		}

		public void UpdateTransUnit(float deltaTime)
		{
			((ReactiveAnimTransUnit)(this)).UpdateSustainTime(((0)) != 0, (deltaTime));
			((ReactiveAnimTransUnit)(this)).UpdateGraphBlendWeight();
			((ReactiveAnimTransUnit)(this)).UpdateAnimState();
			((ReactiveAnimTransUnit)(this)).UpdateSustainTime(((1)) != 0, (deltaTime));
		}

		public void Trans(PerformConfigMeta performConfig)
		{
			if (!((ReactiveAnimTransUnit)(this)).inAnimA && ((ReactiveAnimTransUnit)(this)).LoadAnimA((PerformConfigMeta)(performConfig)))
			{
				((ReactiveAnimTransUnit)(this)).inAnimA = ((1)) != 0;
				lockInAnimA = true;
				((ReactiveAnimTransUnit)(this)).transA2B = ((0)) != 0;
			}
			if (!((ReactiveAnimTransUnit)(this)).inAnimB && ((ReactiveAnimTransUnit)(this)).LoadAnimB((PerformConfigMeta)(performConfig)))
			{
				((ReactiveAnimTransUnit)(this)).inAnimB = ((1)) != 0;
				lockInAnimB = true;
				((ReactiveAnimTransUnit)(this)).transA2B = ((1)) != 0;
			}
		}

		public bool CheckExecuteTransValid()
		{
			((ReactiveAnimTransUnit)(this)).UpdateGraphBlendWeight();
			((ReactiveAnimTransUnit)(this)).UpdateAnimState();
			if (((ReactiveAnimTransUnit)(this)).inAnimA)
			{
				return !((ReactiveAnimTransUnit)(this)).inAnimB;
			}
			return true;
		}

		private bool LoadAnimA(PerformConfigMeta performConfig)
		{
			if ((UnityEngine.Object)(performConfig.animationClip) != (UnityEngine.Object)(null))
			{
				((ReactiveAnimTransUnit)(this)).animAClip = (AnimationClip)(performConfig.animationClip);
				((ReactiveAnimTransUnit)(this)).animAAdditiveAnimClip = (AnimationClip)(performConfig.additiveAnimClip);
				((ReactiveAnimTransUnit)(this)).animAEvents = (List<BodyAnimEventItem>)(performConfig.animEvents);
				((ReactiveAnimTransUnit)(this)).AnimAMirror = ((performConfig.mirror ? ((byte)1) : ((byte)0))) != 0;
				((ReactiveAnimTransUnit)(this)).AnimALoop = ((performConfig.loop ? ((byte)1) : ((byte)0))) != 0;
				((ReactiveAnimTransUnit)(this)).weightA = (Mathf.Clamp01((performConfig.weight)));
				((ReactiveAnimTransUnit)(this)).playingMode = (PlayingMode)((int)performConfig.playingMode);
				((ReactiveAnimTransUnit)(this)).transABBlendType = (BlendType)((int)performConfig.transABBlendType);
				((ReactiveAnimTransUnit)(this)).transStaticBlendType = (BlendType)((int)performConfig.transStaticBlendType);
				((ReactiveAnimTransUnit)(this)).transABCustomCurve = (AnimationCurve)(performConfig.transABCustomCurve);
				((ReactiveAnimTransUnit)(this)).transStaticCustomCurve = (AnimationCurve)(performConfig.transStaticCustomCurve);
				((ReactiveAnimTransUnit)(this)).transABFullTime = (performConfig.transABFullTime);
				((ReactiveAnimTransUnit)(this)).transStaticFullTime = ((performConfig.transStaticFullTime > 0f) ? performConfig.transStaticFullTime : 0.01f);
				if (((ReactiveAnimTransUnit)(this)).playingMode == PlayingMode.EndStop || ((ReactiveAnimTransUnit)(this)).playingMode == PlayingMode.BlendLoop || ((ReactiveAnimTransUnit)(this)).playingMode == PlayingMode.StartThenLoop)
				{
					((ReactiveAnimTransUnit)(this)).animAStartTime = (Mathf.Clamp((performConfig.startCutTime), (0f), (((AnimationClip)(performConfig.animationClip)).length)));
					((ReactiveAnimTransUnit)(this)).animAEndTime = (Mathf.Clamp((performConfig.endCutTime), (((ReactiveAnimTransUnit)(this)).animAStartTime), (((AnimationClip)(performConfig.animationClip)).length - 1E-05f)));
					((ReactiveAnimTransUnit)(this)).animAStartNormalizedTime = (Mathf.Clamp01((((ReactiveAnimTransUnit)(this)).animAStartTime / ((AnimationClip)(((ReactiveAnimTransUnit)(this)).animAClip)).length)));
					((ReactiveAnimTransUnit)(this)).animAEndNormalizedTime = (Mathf.Clamp01((((ReactiveAnimTransUnit)(this)).animAEndTime / ((AnimationClip)(((ReactiveAnimTransUnit)(this)).animAClip)).length)));
				}
				else if (((ReactiveAnimTransUnit)(this)).playingMode == PlayingMode.Loop)
				{
					((ReactiveAnimTransUnit)(this)).animAStartTime = (0f);
					((ReactiveAnimTransUnit)(this)).animAEndTime = (((AnimationClip)(performConfig.animationClip)).length - 1E-05f);
					((ReactiveAnimTransUnit)(this)).animAStartNormalizedTime = (0f);
					((ReactiveAnimTransUnit)(this)).animAEndNormalizedTime = (1f);
				}
				return true;
			}
			return false;
		}

		private bool LoadAnimB(PerformConfigMeta performConfig)
		{
			if ((UnityEngine.Object)(performConfig.animationClip) != (UnityEngine.Object)(null))
			{
				((ReactiveAnimTransUnit)(this)).animBClip = (AnimationClip)(performConfig.animationClip);
				((ReactiveAnimTransUnit)(this)).animBAdditiveAnimClip = (AnimationClip)(performConfig.additiveAnimClip);
				((ReactiveAnimTransUnit)(this)).animBEvents = (List<BodyAnimEventItem>)(performConfig.animEvents);
				((ReactiveAnimTransUnit)(this)).AnimBMirror = ((performConfig.mirror ? ((byte)1) : ((byte)0))) != 0;
				((ReactiveAnimTransUnit)(this)).AnimBLoop = ((performConfig.loop ? ((byte)1) : ((byte)0))) != 0;
				((ReactiveAnimTransUnit)(this)).weightB = (Mathf.Clamp01((performConfig.weight)));
				((ReactiveAnimTransUnit)(this)).playingMode = (PlayingMode)((int)performConfig.playingMode);
				((ReactiveAnimTransUnit)(this)).transABBlendType = (BlendType)((int)performConfig.transABBlendType);
				((ReactiveAnimTransUnit)(this)).transStaticBlendType = (BlendType)((int)performConfig.transStaticBlendType);
				((ReactiveAnimTransUnit)(this)).transABCustomCurve = (AnimationCurve)(performConfig.transABCustomCurve);
				((ReactiveAnimTransUnit)(this)).transStaticCustomCurve = (AnimationCurve)(performConfig.transStaticCustomCurve);
				((ReactiveAnimTransUnit)(this)).transABFullTime = (performConfig.transABFullTime);
				((ReactiveAnimTransUnit)(this)).transStaticFullTime = ((performConfig.transStaticFullTime > 0f) ? performConfig.transStaticFullTime : 0.01f);
				if (((ReactiveAnimTransUnit)(this)).playingMode == PlayingMode.EndStop || ((ReactiveAnimTransUnit)(this)).playingMode == PlayingMode.BlendLoop || ((ReactiveAnimTransUnit)(this)).playingMode == PlayingMode.StartThenLoop)
				{
					((ReactiveAnimTransUnit)(this)).animBStartTime = (Mathf.Clamp((performConfig.startCutTime), (0f), (((AnimationClip)(performConfig.animationClip)).length)));
					((ReactiveAnimTransUnit)(this)).animBEndTime = (Mathf.Clamp((performConfig.endCutTime), (((ReactiveAnimTransUnit)(this)).animBStartTime), (((AnimationClip)(performConfig.animationClip)).length - 1E-05f)));
					((ReactiveAnimTransUnit)(this)).animBStartNormalizedTime = (Mathf.Clamp01((((ReactiveAnimTransUnit)(this)).animBStartTime / ((AnimationClip)(((ReactiveAnimTransUnit)(this)).animBClip)).length)));
					((ReactiveAnimTransUnit)(this)).animBEndNormalizedTime = (Mathf.Clamp01((((ReactiveAnimTransUnit)(this)).animBEndTime / ((AnimationClip)(((ReactiveAnimTransUnit)(this)).animBClip)).length)));
				}
				else if (((ReactiveAnimTransUnit)(this)).playingMode == PlayingMode.Loop)
				{
					((ReactiveAnimTransUnit)(this)).animBStartTime = (0f);
					((ReactiveAnimTransUnit)(this)).animBEndTime = (((AnimationClip)(performConfig.animationClip)).length - 1E-05f);
					((ReactiveAnimTransUnit)(this)).animBStartNormalizedTime = (0f);
					((ReactiveAnimTransUnit)(this)).animBEndNormalizedTime = (1f);
				}
				return true;
			}
			return false;
		}

		private void UpdateSustainTime(bool tailCheck, float deltaTime)
		{
			if (!tailCheck)
			{
				if (((ReactiveAnimTransUnit)(this)).inAnimA)
				{
					((ReactiveAnimTransUnit)(this)).animASustainTime = (((ReactiveAnimTransUnit)(this)).animASustainTime + deltaTime);
				}
				if (((ReactiveAnimTransUnit)(this)).inAnimB)
				{
					((ReactiveAnimTransUnit)(this)).animBSustainTime = (((ReactiveAnimTransUnit)(this)).animBSustainTime + deltaTime);
				}
			}
			if (!((ReactiveAnimTransUnit)(this)).inAnimA)
			{
				((ReactiveAnimTransUnit)(this)).animASustainTime = (0f);
			}
			if (!((ReactiveAnimTransUnit)(this)).inAnimB)
			{
				((ReactiveAnimTransUnit)(this)).animBSustainTime = (0f);
			}
		}

		private void UpdateGraphBlendWeight()
		{
			if (((ReactiveAnimTransUnit)(this)).transStaticFullTime > 0f)
			{
				((ReactiveAnimTransUnit)(this)).animAStaticTransWeight = (StoryFlowBlendCurve.GetStaticPoseTransitionWeight((BlendType)((int)((ReactiveAnimTransUnit)(this)).transStaticBlendType), (((ReactiveAnimTransUnit)(this)).animASustainTime), (((ReactiveAnimTransUnit)(this)).animAStartTime), (((ReactiveAnimTransUnit)(this)).animAEndTime), (((ReactiveAnimTransUnit)(this)).transStaticFullTime), (AnimationCurve)(((ReactiveAnimTransUnit)(this)).transStaticCustomCurve)));
				((ReactiveAnimTransUnit)(this)).animBStaticTransWeight = (StoryFlowBlendCurve.GetStaticPoseTransitionWeight((BlendType)((int)((ReactiveAnimTransUnit)(this)).transStaticBlendType), (((ReactiveAnimTransUnit)(this)).animBSustainTime), (((ReactiveAnimTransUnit)(this)).animBStartTime), (((ReactiveAnimTransUnit)(this)).animBEndTime), (((ReactiveAnimTransUnit)(this)).transStaticFullTime), (AnimationCurve)(((ReactiveAnimTransUnit)(this)).transStaticCustomCurve)));
			}
			else if (((ReactiveAnimTransUnit)(this)).transStaticFullTime == 0f)
			{
				((ReactiveAnimTransUnit)(this)).animAStaticTransWeight = (1f);
				((ReactiveAnimTransUnit)(this)).animBStaticTransWeight = (1f);
			}
			else
			{
				((ReactiveAnimTransUnit)(this)).animAStaticTransWeight = (0f);
				((ReactiveAnimTransUnit)(this)).animBStaticTransWeight = (0f);
			}
			if (((ReactiveAnimTransUnit)(this)).transA2B)
			{
				if (((ReactiveAnimTransUnit)(this)).transABFullTime > 0f)
				{
					((ReactiveAnimTransUnit)(this)).animABTransWeight = (Mathf.Clamp01((((ReactiveAnimTransUnit)(this)).animBSustainTime / ((ReactiveAnimTransUnit)(this)).transABFullTime)));
					((ReactiveAnimTransUnit)(this)).animABTransWeight = (StoryFlowBlendCurve.Evaluate((BlendType)((int)((ReactiveAnimTransUnit)(this)).transABBlendType), (((ReactiveAnimTransUnit)(this)).animABTransWeight), (AnimationCurve)(((ReactiveAnimTransUnit)(this)).transABCustomCurve)));
				}
				else
				{
					((ReactiveAnimTransUnit)(this)).animABTransWeight = (1f);
				}
			}
			else if (((ReactiveAnimTransUnit)(this)).transABFullTime > 0f)
			{
				((ReactiveAnimTransUnit)(this)).animABTransWeight = (Mathf.Clamp01((((ReactiveAnimTransUnit)(this)).animASustainTime / ((ReactiveAnimTransUnit)(this)).transABFullTime)));
				((ReactiveAnimTransUnit)(this)).animABTransWeight = (1f - StoryFlowBlendCurve.Evaluate((BlendType)((int)((ReactiveAnimTransUnit)(this)).transABBlendType), (((ReactiveAnimTransUnit)(this)).animABTransWeight), (AnimationCurve)(((ReactiveAnimTransUnit)(this)).transABCustomCurve)));
			}
			else
			{
				((ReactiveAnimTransUnit)(this)).animABTransWeight = (0f);
			}
			((ReactiveAnimTransUnit)(this)).weightLerpAB = (Mathf.Clamp01((Mathf.Lerp((((ReactiveAnimTransUnit)(this)).weightA), (((ReactiveAnimTransUnit)(this)).weightB), (((ReactiveAnimTransUnit)(this)).animABTransWeight)))));
		}

		private void UpdateAnimState()
		{
			if (((ReactiveAnimTransUnit)(this)).animABTransWeight <= 0.0001f && !lockInAnimB)
			{
				((ReactiveAnimTransUnit)(this)).inAnimB = ((0)) != 0;
				lockInAnimA = false;
			}
			if (((ReactiveAnimTransUnit)(this)).animABTransWeight >= 0.9999f && !lockInAnimA)
			{
				((ReactiveAnimTransUnit)(this)).inAnimA = ((0)) != 0;
				lockInAnimB = false;
			}
		}
	}
}
