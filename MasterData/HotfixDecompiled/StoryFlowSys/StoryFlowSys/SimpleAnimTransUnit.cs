namespace StoryFlowSys
{
	[ExecuteAlways]
	public class SimpleAnimTransUnit
	{
		private bool lockInAnimA;

		private bool lockInAnimB;

		public PlayingMode playingMode { get; private set; }

		public AnimationClip animAClip { get; private set; }

		public AnimationClip animBClip { get; private set; }

		public float animAStartTime { get; private set; }

		public float animBStartTime { get; private set; }

		public float animAEndTime { get; private set; }

		public float animBEndTime { get; private set; }

		public bool AnimAMirror { get; private set; }

		public bool AnimBMirror { get; private set; }

		public bool AnimALoop { get; private set; }

		public bool AnimBLoop { get; private set; }

		public float animABTransWeight { get; private set; }

		public bool inAnimA { get; private set; }

		public bool inAnimB { get; private set; }

		public bool transA2B { get; private set; }

		public float animASustainTime { get; private set; }

		public float animBSustainTime { get; private set; }

		public BlendType transABBlendType { get; private set; }

		public float transABFullTime { get; private set; }

		public BlendType transStaticBlendType { get; private set; }

		public float transStaticFullTime { get; private set; }

		public AnimationCurve transABCustomCurve { get; private set; }

		public AnimationCurve transStaticCustomCurve { get; private set; }

		public float animAStaticTransWeight { get; private set; }

		public float animBStaticTransWeight { get; private set; }

		public float weightA { get; private set; }

		public float weightB { get; private set; }

		public float weightLerpAB { get; private set; }

		public void InitTransUnit(SimplePerformConfigMeta initPerformConfig)
		{
			((SimpleAnimTransUnit)(this)).LoadAnimA((SimplePerformConfigMeta)(initPerformConfig));
			((SimpleAnimTransUnit)(this)).transA2B = ((0)) != 0;
			((SimpleAnimTransUnit)(this)).inAnimA = ((1)) != 0;
			((SimpleAnimTransUnit)(this)).inAnimB = ((0)) != 0;
			((SimpleAnimTransUnit)(this)).animASustainTime = (((SimpleAnimTransUnit)(this)).transABFullTime);
			((SimpleAnimTransUnit)(this)).animBSustainTime = (0f);
			((SimpleAnimTransUnit)(this)).UpdateGraphBlendWeight();
		}

		public void ResetTransUnit()
		{
			if (((SimpleAnimTransUnit)(this)).transA2B)
			{
				((SimpleAnimTransUnit)(this)).inAnimA = ((0)) != 0;
				((SimpleAnimTransUnit)(this)).inAnimB = ((1)) != 0;
				((SimpleAnimTransUnit)(this)).animBSustainTime = (Mathf.Max((((SimpleAnimTransUnit)(this)).animBSustainTime), (((SimpleAnimTransUnit)(this)).transABFullTime)));
				((SimpleAnimTransUnit)(this)).animASustainTime = (0f);
			}
			else
			{
				((SimpleAnimTransUnit)(this)).inAnimA = ((1)) != 0;
				((SimpleAnimTransUnit)(this)).inAnimB = ((0)) != 0;
				((SimpleAnimTransUnit)(this)).animASustainTime = (Mathf.Max((((SimpleAnimTransUnit)(this)).animASustainTime), (((SimpleAnimTransUnit)(this)).transABFullTime)));
				((SimpleAnimTransUnit)(this)).animBSustainTime = (0f);
			}
			lockInAnimA = false;
			lockInAnimB = false;
			((SimpleAnimTransUnit)(this)).UpdateGraphBlendWeight();
		}

		public void UpdateTransUnit(float deltaTime)
		{
			((SimpleAnimTransUnit)(this)).UpdateSustainTime(((0)) != 0, (deltaTime));
			((SimpleAnimTransUnit)(this)).UpdateGraphBlendWeight();
			((SimpleAnimTransUnit)(this)).UpdateAnimState();
			((SimpleAnimTransUnit)(this)).UpdateSustainTime(((1)) != 0, (deltaTime));
		}

		public void Trans(SimplePerformConfigMeta performConfig)
		{
			if (!((SimpleAnimTransUnit)(this)).inAnimA && ((SimpleAnimTransUnit)(this)).LoadAnimA((SimplePerformConfigMeta)(performConfig)))
			{
				((SimpleAnimTransUnit)(this)).inAnimA = ((1)) != 0;
				lockInAnimA = true;
				((SimpleAnimTransUnit)(this)).transA2B = ((0)) != 0;
			}
			if (!((SimpleAnimTransUnit)(this)).inAnimB && ((SimpleAnimTransUnit)(this)).LoadAnimB((SimplePerformConfigMeta)(performConfig)))
			{
				((SimpleAnimTransUnit)(this)).inAnimB = ((1)) != 0;
				lockInAnimB = true;
				((SimpleAnimTransUnit)(this)).transA2B = ((1)) != 0;
			}
		}

		public bool CheckExecuteTransValid()
		{
			((SimpleAnimTransUnit)(this)).UpdateGraphBlendWeight();
			((SimpleAnimTransUnit)(this)).UpdateAnimState();
			if (((SimpleAnimTransUnit)(this)).inAnimA)
			{
				return !((SimpleAnimTransUnit)(this)).inAnimB;
			}
			return true;
		}

		private bool LoadAnimA(SimplePerformConfigMeta performConfig)
		{
			if ((UnityEngine.Object)(performConfig.animationClip) != (UnityEngine.Object)(null))
			{
				((SimpleAnimTransUnit)(this)).animAClip = (AnimationClip)(performConfig.animationClip);
				((SimpleAnimTransUnit)(this)).weightA = (Mathf.Clamp01((performConfig.weight)));
				((SimpleAnimTransUnit)(this)).playingMode = (PlayingMode)((int)performConfig.playingMode);
				((SimpleAnimTransUnit)(this)).AnimAMirror = ((performConfig.mirror ? ((byte)1) : ((byte)0))) != 0;
				((SimpleAnimTransUnit)(this)).AnimALoop = ((performConfig.loop ? ((byte)1) : ((byte)0))) != 0;
				((SimpleAnimTransUnit)(this)).animAStartTime = (Mathf.Clamp((performConfig.startCutTime), (0f), (((AnimationClip)(performConfig.animationClip)).length - 1E-05f)));
				((SimpleAnimTransUnit)(this)).animAEndTime = (Mathf.Clamp((performConfig.endCutTime), (((SimpleAnimTransUnit)(this)).animAStartTime), (((AnimationClip)(performConfig.animationClip)).length - 1E-05f)));
				((SimpleAnimTransUnit)(this)).transABBlendType = (BlendType)((int)performConfig.transABBlendType);
				((SimpleAnimTransUnit)(this)).transABFullTime = (performConfig.transABFullTime);
				((SimpleAnimTransUnit)(this)).transStaticBlendType = (BlendType)((int)performConfig.transStaticBlendType);
				((SimpleAnimTransUnit)(this)).transStaticFullTime = (Mathf.Max((0f), (performConfig.transStaticFullTime)));
				((SimpleAnimTransUnit)(this)).transABCustomCurve = (AnimationCurve)(performConfig.transABCustomCurve);
				((SimpleAnimTransUnit)(this)).transStaticCustomCurve = (AnimationCurve)(performConfig.transStaticCustomCurve);
				return true;
			}
			return false;
		}

		private bool LoadAnimB(SimplePerformConfigMeta performConfig)
		{
			if ((UnityEngine.Object)(performConfig.animationClip) != (UnityEngine.Object)(null))
			{
				((SimpleAnimTransUnit)(this)).animBClip = (AnimationClip)(performConfig.animationClip);
				((SimpleAnimTransUnit)(this)).weightB = (Mathf.Clamp01((performConfig.weight)));
				((SimpleAnimTransUnit)(this)).playingMode = (PlayingMode)((int)performConfig.playingMode);
				((SimpleAnimTransUnit)(this)).AnimBMirror = ((performConfig.mirror ? ((byte)1) : ((byte)0))) != 0;
				((SimpleAnimTransUnit)(this)).AnimBLoop = ((performConfig.loop ? ((byte)1) : ((byte)0))) != 0;
				((SimpleAnimTransUnit)(this)).animBStartTime = (Mathf.Clamp((performConfig.startCutTime), (0f), (((AnimationClip)(performConfig.animationClip)).length - 1E-05f)));
				((SimpleAnimTransUnit)(this)).animBEndTime = (Mathf.Clamp((performConfig.endCutTime), (((SimpleAnimTransUnit)(this)).animBStartTime), (((AnimationClip)(performConfig.animationClip)).length - 1E-05f)));
				((SimpleAnimTransUnit)(this)).transABBlendType = (BlendType)((int)performConfig.transABBlendType);
				((SimpleAnimTransUnit)(this)).transABFullTime = (performConfig.transABFullTime);
				((SimpleAnimTransUnit)(this)).transStaticBlendType = (BlendType)((int)performConfig.transStaticBlendType);
				((SimpleAnimTransUnit)(this)).transStaticFullTime = (Mathf.Max((0f), (performConfig.transStaticFullTime)));
				((SimpleAnimTransUnit)(this)).transABCustomCurve = (AnimationCurve)(performConfig.transABCustomCurve);
				((SimpleAnimTransUnit)(this)).transStaticCustomCurve = (AnimationCurve)(performConfig.transStaticCustomCurve);
				return true;
			}
			return false;
		}

		private void UpdateSustainTime(bool tailCheck, float deltaTime)
		{
			if (!tailCheck)
			{
				if (((SimpleAnimTransUnit)(this)).inAnimA)
				{
					((SimpleAnimTransUnit)(this)).animASustainTime = (((SimpleAnimTransUnit)(this)).animASustainTime + deltaTime);
				}
				if (((SimpleAnimTransUnit)(this)).inAnimB)
				{
					((SimpleAnimTransUnit)(this)).animBSustainTime = (((SimpleAnimTransUnit)(this)).animBSustainTime + deltaTime);
				}
			}
			if (!((SimpleAnimTransUnit)(this)).inAnimA)
			{
				((SimpleAnimTransUnit)(this)).animASustainTime = (0f);
			}
			if (!((SimpleAnimTransUnit)(this)).inAnimB)
			{
				((SimpleAnimTransUnit)(this)).animBSustainTime = (0f);
			}
		}

		private void UpdateStaticTransWeight()
		{
			bool flag = ((SimpleAnimTransUnit)(this)).playingMode == PlayingMode.EndStop;
			((SimpleAnimTransUnit)(this)).animAStaticTransWeight = ((flag && ((SimpleAnimTransUnit)(this)).inAnimA && (UnityEngine.Object)(((SimpleAnimTransUnit)(this)).animAClip) != (UnityEngine.Object)(null)) ? StoryFlowBlendCurve.GetStaticPoseTransitionWeight((BlendType)((int)((SimpleAnimTransUnit)(this)).transStaticBlendType), (((SimpleAnimTransUnit)(this)).animASustainTime), (((SimpleAnimTransUnit)(this)).animAStartTime), (((SimpleAnimTransUnit)(this)).animAEndTime), (((SimpleAnimTransUnit)(this)).transStaticFullTime), (AnimationCurve)(((SimpleAnimTransUnit)(this)).transStaticCustomCurve)) : 0f);
			((SimpleAnimTransUnit)(this)).animBStaticTransWeight = ((flag && ((SimpleAnimTransUnit)(this)).inAnimB && (UnityEngine.Object)(((SimpleAnimTransUnit)(this)).animBClip) != (UnityEngine.Object)(null)) ? StoryFlowBlendCurve.GetStaticPoseTransitionWeight((BlendType)((int)((SimpleAnimTransUnit)(this)).transStaticBlendType), (((SimpleAnimTransUnit)(this)).animBSustainTime), (((SimpleAnimTransUnit)(this)).animBStartTime), (((SimpleAnimTransUnit)(this)).animBEndTime), (((SimpleAnimTransUnit)(this)).transStaticFullTime), (AnimationCurve)(((SimpleAnimTransUnit)(this)).transStaticCustomCurve)) : 0f);
		}

		private void UpdateGraphBlendWeight()
		{
			((SimpleAnimTransUnit)(this)).UpdateStaticTransWeight();
			if (((SimpleAnimTransUnit)(this)).transA2B)
			{
				if (((SimpleAnimTransUnit)(this)).transABFullTime > 0f)
				{
					((SimpleAnimTransUnit)(this)).animABTransWeight = (Mathf.Clamp01((((SimpleAnimTransUnit)(this)).animBSustainTime / ((SimpleAnimTransUnit)(this)).transABFullTime)));
					((SimpleAnimTransUnit)(this)).animABTransWeight = (StoryFlowBlendCurve.Evaluate((BlendType)((int)((SimpleAnimTransUnit)(this)).transABBlendType), (((SimpleAnimTransUnit)(this)).animABTransWeight), (AnimationCurve)(((SimpleAnimTransUnit)(this)).transABCustomCurve)));
				}
				else
				{
					((SimpleAnimTransUnit)(this)).animABTransWeight = (1f);
				}
			}
			else if (((SimpleAnimTransUnit)(this)).transABFullTime > 0f)
			{
				((SimpleAnimTransUnit)(this)).animABTransWeight = (Mathf.Clamp01((((SimpleAnimTransUnit)(this)).animASustainTime / ((SimpleAnimTransUnit)(this)).transABFullTime)));
				((SimpleAnimTransUnit)(this)).animABTransWeight = (1f - StoryFlowBlendCurve.Evaluate((BlendType)((int)((SimpleAnimTransUnit)(this)).transABBlendType), (((SimpleAnimTransUnit)(this)).animABTransWeight), (AnimationCurve)(((SimpleAnimTransUnit)(this)).transABCustomCurve)));
			}
			else
			{
				((SimpleAnimTransUnit)(this)).animABTransWeight = (0f);
			}
			((SimpleAnimTransUnit)(this)).weightLerpAB = (Mathf.Clamp01((Mathf.Lerp((((SimpleAnimTransUnit)(this)).weightA), (((SimpleAnimTransUnit)(this)).weightB), (((SimpleAnimTransUnit)(this)).animABTransWeight)))));
		}

		private void UpdateAnimState()
		{
			if (((SimpleAnimTransUnit)(this)).animABTransWeight == 0f && !lockInAnimB)
			{
				((SimpleAnimTransUnit)(this)).inAnimB = ((0)) != 0;
				lockInAnimA = false;
			}
			if (((SimpleAnimTransUnit)(this)).animABTransWeight == 1f && !lockInAnimA)
			{
				((SimpleAnimTransUnit)(this)).inAnimA = ((0)) != 0;
				lockInAnimB = false;
			}
		}
	}
}
