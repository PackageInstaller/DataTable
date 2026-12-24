namespace StoryFlowSys
{
	[ExecuteAlways]
	public class PureTransUnit
	{
		private bool lockInA;

		private bool lockInB;

		public float ABTransWeight { get; private set; }

		public bool inA { get; private set; }

		public bool inB { get; private set; }

		public bool transA2B { get; private set; }

		public float ASustainTime { get; private set; }

		public float BSustainTime { get; private set; }

		public BlendType transABBlendType { get; private set; }

		public AnimationCurve transABCustomCurve { get; private set; }

		public float transABFullTime { get; private set; }

		public float weightA { get; private set; }

		public float weightB { get; private set; }

		public float weightLerpAB { get; private set; }

		public PureTransUnit(bool isAInit)
		{
			ABTransConfigMeta aBTransConfigMeta = new ABTransConfigMeta
			{
				transABBlendType = BlendType.Linear,
				transABFullTime = 0f
			};
			if (isAInit)
			{
				((PureTransUnit)(this)).LoadA((ABTransConfigMeta)(aBTransConfigMeta));
				((PureTransUnit)(this)).transA2B = ((0)) != 0;
				((PureTransUnit)(this)).inA = ((1)) != 0;
				((PureTransUnit)(this)).inB = ((0)) != 0;
				((PureTransUnit)(this)).ASustainTime = (((PureTransUnit)(this)).transABFullTime);
				((PureTransUnit)(this)).BSustainTime = (0f);
			}
			else
			{
				((PureTransUnit)(this)).LoadB((ABTransConfigMeta)(aBTransConfigMeta));
				((PureTransUnit)(this)).transA2B = ((1)) != 0;
				((PureTransUnit)(this)).inA = ((0)) != 0;
				((PureTransUnit)(this)).inB = ((1)) != 0;
				((PureTransUnit)(this)).BSustainTime = (((PureTransUnit)(this)).transABFullTime);
				((PureTransUnit)(this)).ASustainTime = (0f);
			}
			((PureTransUnit)(this)).UpdateGraphBlendWeight();
		}

		public void ResetTransUnit()
		{
			if (((PureTransUnit)(this)).transA2B)
			{
				((PureTransUnit)(this)).inA = ((0)) != 0;
				((PureTransUnit)(this)).inB = ((1)) != 0;
				((PureTransUnit)(this)).BSustainTime = (Mathf.Max((((PureTransUnit)(this)).BSustainTime), (((PureTransUnit)(this)).transABFullTime)));
				((PureTransUnit)(this)).ASustainTime = (0f);
			}
			else
			{
				((PureTransUnit)(this)).inA = ((1)) != 0;
				((PureTransUnit)(this)).inB = ((0)) != 0;
				((PureTransUnit)(this)).ASustainTime = (Mathf.Max((((PureTransUnit)(this)).ASustainTime), (((PureTransUnit)(this)).transABFullTime)));
				((PureTransUnit)(this)).BSustainTime = (0f);
			}
			lockInA = false;
			lockInB = false;
			((PureTransUnit)(this)).UpdateGraphBlendWeight();
		}

		public void UpdateTransUnit(float deltaTime)
		{
			((PureTransUnit)(this)).UpdateSustainTime(((0)) != 0, (deltaTime));
			((PureTransUnit)(this)).UpdateGraphBlendWeight();
			((PureTransUnit)(this)).UpdateState();
			((PureTransUnit)(this)).UpdateSustainTime(((1)) != 0, (deltaTime));
		}

		public void TransToA(ABTransConfigMeta performConfig)
		{
			if (!((PureTransUnit)(this)).inA && ((PureTransUnit)(this)).LoadA((ABTransConfigMeta)(performConfig)))
			{
				((PureTransUnit)(this)).inA = ((1)) != 0;
				lockInA = true;
				((PureTransUnit)(this)).transA2B = ((0)) != 0;
			}
		}

		public void TransToB(ABTransConfigMeta performConfig)
		{
			if (!((PureTransUnit)(this)).inB && ((PureTransUnit)(this)).LoadB((ABTransConfigMeta)(performConfig)))
			{
				((PureTransUnit)(this)).inB = ((1)) != 0;
				lockInB = true;
				((PureTransUnit)(this)).transA2B = ((1)) != 0;
			}
		}

		public bool CheckExecuteTransValid()
		{
			((PureTransUnit)(this)).UpdateGraphBlendWeight();
			((PureTransUnit)(this)).UpdateState();
			if (((PureTransUnit)(this)).inA)
			{
				return !((PureTransUnit)(this)).inB;
			}
			return true;
		}

		private bool LoadA(ABTransConfigMeta performConfig)
		{
			((PureTransUnit)(this)).weightA = (performConfig.weight);
			((PureTransUnit)(this)).transABBlendType = (BlendType)((int)performConfig.transABBlendType);
			((PureTransUnit)(this)).transABFullTime = (performConfig.transABFullTime);
			((PureTransUnit)(this)).transABCustomCurve = (AnimationCurve)(performConfig.transABCustomCurve);
			return true;
		}

		private bool LoadB(ABTransConfigMeta performConfig)
		{
			((PureTransUnit)(this)).weightB = (performConfig.weight);
			((PureTransUnit)(this)).transABBlendType = (BlendType)((int)performConfig.transABBlendType);
			((PureTransUnit)(this)).transABFullTime = (performConfig.transABFullTime);
			((PureTransUnit)(this)).transABCustomCurve = (AnimationCurve)(performConfig.transABCustomCurve);
			return true;
		}

		private void UpdateSustainTime(bool tailCheck, float deltaTime)
		{
			if (!tailCheck)
			{
				if (((PureTransUnit)(this)).inA)
				{
					((PureTransUnit)(this)).ASustainTime = (((PureTransUnit)(this)).ASustainTime + deltaTime);
				}
				if (((PureTransUnit)(this)).inB)
				{
					((PureTransUnit)(this)).BSustainTime = (((PureTransUnit)(this)).BSustainTime + deltaTime);
				}
			}
			if (!((PureTransUnit)(this)).inA)
			{
				((PureTransUnit)(this)).ASustainTime = (0f);
			}
			if (!((PureTransUnit)(this)).inB)
			{
				((PureTransUnit)(this)).BSustainTime = (0f);
			}
		}

		private void UpdateGraphBlendWeight()
		{
			if (((PureTransUnit)(this)).transA2B)
			{
				if (((PureTransUnit)(this)).transABFullTime > 0f)
				{
					((PureTransUnit)(this)).ABTransWeight = (Mathf.Clamp01((((PureTransUnit)(this)).BSustainTime / ((PureTransUnit)(this)).transABFullTime)));
					((PureTransUnit)(this)).ABTransWeight = (StoryFlowBlendCurve.Evaluate((BlendType)((int)((PureTransUnit)(this)).transABBlendType), (((PureTransUnit)(this)).ABTransWeight), (AnimationCurve)(((PureTransUnit)(this)).transABCustomCurve)));
				}
				else
				{
					((PureTransUnit)(this)).ABTransWeight = (1f);
				}
			}
			else if (((PureTransUnit)(this)).transABFullTime > 0f)
			{
				((PureTransUnit)(this)).ABTransWeight = (Mathf.Clamp01((((PureTransUnit)(this)).ASustainTime / ((PureTransUnit)(this)).transABFullTime)));
				((PureTransUnit)(this)).ABTransWeight = (1f - StoryFlowBlendCurve.Evaluate((BlendType)((int)((PureTransUnit)(this)).transABBlendType), (((PureTransUnit)(this)).ABTransWeight), (AnimationCurve)(((PureTransUnit)(this)).transABCustomCurve)));
			}
			else
			{
				((PureTransUnit)(this)).ABTransWeight = (0f);
			}
			((PureTransUnit)(this)).weightLerpAB = (Mathf.Clamp01((Mathf.Lerp((((PureTransUnit)(this)).weightA), (((PureTransUnit)(this)).weightB), (((PureTransUnit)(this)).ABTransWeight)))));
		}

		private void UpdateState()
		{
			if (((PureTransUnit)(this)).ABTransWeight == 0f && !lockInB)
			{
				((PureTransUnit)(this)).inB = ((0)) != 0;
				lockInA = false;
			}
			if (((PureTransUnit)(this)).ABTransWeight == 1f && !lockInA)
			{
				((PureTransUnit)(this)).inA = ((0)) != 0;
				lockInB = false;
			}
		}
	}
}
