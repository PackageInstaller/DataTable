namespace StoryFlowSys
{
	[ExecuteAlways]
	public class CinemaAnimTransUnit
	{
		private bool lockInAnimA;

		private bool lockInAnimB;

		public AnimationClip animAClip { get; private set; }

		public AnimationClip animAdditiveAClip { get; private set; }

		public AnimationClip animBClip { get; private set; }

		public AnimationClip animAdditiveBClip { get; private set; }

		public float animABTransWeight { get; private set; }

		public float animAStartCutTime { get; private set; }

		public float animAEndCutTime { get; private set; }

		public float animBStartCutTime { get; private set; }

		public float animBEndCutTime { get; private set; }

		public bool animALoop { get; private set; }

		public bool animBLoop { get; private set; }

		public bool inAnimA { get; private set; }

		public bool inAnimB { get; private set; }

		public bool transA2B { get; private set; }

		public float animASustainTime { get; private set; }

		public float animBSustainTime { get; private set; }

		public BlendType transABBlendType { get; private set; }

		public AnimationCurve transABCustomCurve { get; private set; }

		public float transABFullTime { get; private set; }

		public bool UseOutsiteTime { get; set; }

		public float OutsiteTime { get; set; }

		public void InitTransUnit(CinemaPerformConfigMeta initPerformConfig)
		{
			((CinemaAnimTransUnit)(this)).LoadAnimA((CinemaPerformConfigMeta)(initPerformConfig));
			((CinemaAnimTransUnit)(this)).transA2B = ((0)) != 0;
			((CinemaAnimTransUnit)(this)).inAnimA = ((1)) != 0;
			((CinemaAnimTransUnit)(this)).inAnimB = ((0)) != 0;
			((CinemaAnimTransUnit)(this)).animASustainTime = (((CinemaAnimTransUnit)(this)).transABFullTime);
			((CinemaAnimTransUnit)(this)).animBSustainTime = (0f);
			((CinemaAnimTransUnit)(this)).UpdateGraphBlendWeight();
		}

		public void ResetTransUnit()
		{
			if (((CinemaAnimTransUnit)(this)).transA2B)
			{
				((CinemaAnimTransUnit)(this)).inAnimA = ((0)) != 0;
				((CinemaAnimTransUnit)(this)).inAnimB = ((1)) != 0;
				((CinemaAnimTransUnit)(this)).animBSustainTime = (Mathf.Max((((CinemaAnimTransUnit)(this)).animBSustainTime), (((CinemaAnimTransUnit)(this)).transABFullTime)));
				((CinemaAnimTransUnit)(this)).animASustainTime = (0f);
			}
			else
			{
				((CinemaAnimTransUnit)(this)).inAnimA = ((1)) != 0;
				((CinemaAnimTransUnit)(this)).inAnimB = ((0)) != 0;
				((CinemaAnimTransUnit)(this)).animASustainTime = (Mathf.Max((((CinemaAnimTransUnit)(this)).animASustainTime), (((CinemaAnimTransUnit)(this)).transABFullTime)));
				((CinemaAnimTransUnit)(this)).animBSustainTime = (0f);
			}
			if (((CinemaAnimTransUnit)(this)).UseOutsiteTime)
			{
				((CinemaAnimTransUnit)(this)).OutsiteTime = (Mathf.Max((((CinemaAnimTransUnit)(this)).OutsiteTime), (((CinemaAnimTransUnit)(this)).transABFullTime)));
			}
			lockInAnimA = false;
			lockInAnimB = false;
			((CinemaAnimTransUnit)(this)).UpdateGraphBlendWeight();
		}

		public void UpdateTransUnit(float deltaTime)
		{
			((CinemaAnimTransUnit)(this)).UpdateSustainTime(((0)) != 0, (deltaTime));
			((CinemaAnimTransUnit)(this)).UpdateGraphBlendWeight();
			((CinemaAnimTransUnit)(this)).UpdateAnimState();
			((CinemaAnimTransUnit)(this)).UpdateSustainTime(((1)) != 0, (deltaTime));
		}

		public void Trans(CinemaPerformConfigMeta performConfig)
		{
			if (!((CinemaAnimTransUnit)(this)).inAnimA && ((CinemaAnimTransUnit)(this)).LoadAnimA((CinemaPerformConfigMeta)(performConfig)))
			{
				((CinemaAnimTransUnit)(this)).inAnimA = ((1)) != 0;
				lockInAnimA = true;
				((CinemaAnimTransUnit)(this)).transA2B = ((0)) != 0;
			}
			if (!((CinemaAnimTransUnit)(this)).inAnimB && ((CinemaAnimTransUnit)(this)).LoadAnimB((CinemaPerformConfigMeta)(performConfig)))
			{
				((CinemaAnimTransUnit)(this)).inAnimB = ((1)) != 0;
				lockInAnimB = true;
				((CinemaAnimTransUnit)(this)).transA2B = ((1)) != 0;
			}
		}

		public bool CheckExecuteTransValid()
		{
			((CinemaAnimTransUnit)(this)).UpdateGraphBlendWeight();
			((CinemaAnimTransUnit)(this)).UpdateAnimState();
			if (((CinemaAnimTransUnit)(this)).inAnimA)
			{
				return !((CinemaAnimTransUnit)(this)).inAnimB;
			}
			return true;
		}

		private bool LoadAnimA(CinemaPerformConfigMeta performConfig)
		{
			if ((UnityEngine.Object)(performConfig.animationClip) != (UnityEngine.Object)(null))
			{
				((CinemaAnimTransUnit)(this)).animAClip = (AnimationClip)(performConfig.animationClip);
				((CinemaAnimTransUnit)(this)).animAdditiveAClip = (AnimationClip)(performConfig.additiveAnimClip);
				((CinemaAnimTransUnit)(this)).animAStartCutTime = (performConfig.startCutTime);
				((CinemaAnimTransUnit)(this)).animAEndCutTime = (performConfig.endCutTime);
				((CinemaAnimTransUnit)(this)).animALoop = ((performConfig.loop ? ((byte)1) : ((byte)0))) != 0;
				((CinemaAnimTransUnit)(this)).transABBlendType = (BlendType)((int)performConfig.transABBlendType);
				((CinemaAnimTransUnit)(this)).transABFullTime = (performConfig.transABFullTime);
				((CinemaAnimTransUnit)(this)).transABCustomCurve = (AnimationCurve)(performConfig.transABCustomCurve);
				return true;
			}
			return false;
		}

		private bool LoadAnimB(CinemaPerformConfigMeta performConfig)
		{
			if ((UnityEngine.Object)(performConfig.animationClip) != (UnityEngine.Object)(null))
			{
				((CinemaAnimTransUnit)(this)).animBClip = (AnimationClip)(performConfig.animationClip);
				((CinemaAnimTransUnit)(this)).animAdditiveBClip = (AnimationClip)(performConfig.additiveAnimClip);
				((CinemaAnimTransUnit)(this)).animBStartCutTime = (performConfig.startCutTime);
				((CinemaAnimTransUnit)(this)).animBEndCutTime = (performConfig.endCutTime);
				((CinemaAnimTransUnit)(this)).animBLoop = ((performConfig.loop ? ((byte)1) : ((byte)0))) != 0;
				((CinemaAnimTransUnit)(this)).transABBlendType = (BlendType)((int)performConfig.transABBlendType);
				((CinemaAnimTransUnit)(this)).transABFullTime = (performConfig.transABFullTime);
				((CinemaAnimTransUnit)(this)).transABCustomCurve = (AnimationCurve)(performConfig.transABCustomCurve);
				return true;
			}
			return false;
		}

		private void UpdateSustainTime(bool tailCheck, float deltaTime)
		{
			if (!tailCheck)
			{
				if (((CinemaAnimTransUnit)(this)).UseOutsiteTime)
				{
					if (((CinemaAnimTransUnit)(this)).inAnimA)
					{
						((CinemaAnimTransUnit)(this)).animASustainTime = (((CinemaAnimTransUnit)(this)).OutsiteTime);
					}
					if (((CinemaAnimTransUnit)(this)).inAnimB)
					{
						((CinemaAnimTransUnit)(this)).animBSustainTime = (((CinemaAnimTransUnit)(this)).OutsiteTime);
					}
				}
				else
				{
					if (((CinemaAnimTransUnit)(this)).inAnimA)
					{
						((CinemaAnimTransUnit)(this)).animASustainTime = (((CinemaAnimTransUnit)(this)).animASustainTime + deltaTime);
					}
					if (((CinemaAnimTransUnit)(this)).inAnimB)
					{
						((CinemaAnimTransUnit)(this)).animBSustainTime = (((CinemaAnimTransUnit)(this)).animBSustainTime + deltaTime);
					}
				}
			}
			if (!((CinemaAnimTransUnit)(this)).inAnimA)
			{
				((CinemaAnimTransUnit)(this)).animASustainTime = (0f);
			}
			if (!((CinemaAnimTransUnit)(this)).inAnimB)
			{
				((CinemaAnimTransUnit)(this)).animBSustainTime = (0f);
			}
		}

		private void UpdateGraphBlendWeight()
		{
			if (((CinemaAnimTransUnit)(this)).transA2B)
			{
				if (((CinemaAnimTransUnit)(this)).transABFullTime > 0f)
				{
					((CinemaAnimTransUnit)(this)).animABTransWeight = (Mathf.Clamp01((((CinemaAnimTransUnit)(this)).animBSustainTime / ((CinemaAnimTransUnit)(this)).transABFullTime)));
					((CinemaAnimTransUnit)(this)).animABTransWeight = (StoryFlowBlendCurve.Evaluate((BlendType)((int)((CinemaAnimTransUnit)(this)).transABBlendType), (((CinemaAnimTransUnit)(this)).animABTransWeight), (AnimationCurve)(((CinemaAnimTransUnit)(this)).transABCustomCurve)));
				}
				else
				{
					((CinemaAnimTransUnit)(this)).animABTransWeight = (1f);
				}
			}
			else if (((CinemaAnimTransUnit)(this)).transABFullTime > 0f)
			{
				((CinemaAnimTransUnit)(this)).animABTransWeight = (Mathf.Clamp01((((CinemaAnimTransUnit)(this)).animASustainTime / ((CinemaAnimTransUnit)(this)).transABFullTime)));
				((CinemaAnimTransUnit)(this)).animABTransWeight = (1f - StoryFlowBlendCurve.Evaluate((BlendType)((int)((CinemaAnimTransUnit)(this)).transABBlendType), (((CinemaAnimTransUnit)(this)).animABTransWeight), (AnimationCurve)(((CinemaAnimTransUnit)(this)).transABCustomCurve)));
			}
			else
			{
				((CinemaAnimTransUnit)(this)).animABTransWeight = (0f);
			}
		}

		private void UpdateAnimState()
		{
			if (((CinemaAnimTransUnit)(this)).animABTransWeight == 0f && !lockInAnimB)
			{
				((CinemaAnimTransUnit)(this)).inAnimB = ((0)) != 0;
				lockInAnimA = false;
			}
			if (((CinemaAnimTransUnit)(this)).animABTransWeight == 1f && !lockInAnimA)
			{
				((CinemaAnimTransUnit)(this)).inAnimA = ((0)) != 0;
				lockInAnimB = false;
			}
		}
	}
}
