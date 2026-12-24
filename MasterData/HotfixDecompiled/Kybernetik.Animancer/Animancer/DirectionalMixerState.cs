namespace Animancer
{
	public class DirectionalMixerState : Vector2MixerState, ICopyable<DirectionalMixerState>
	{
		private float[] _ThresholdMagnitudes;

		private Vector2[][] _BlendFactors;

		private bool _BlendFactorsAreDirty = true;

		private const float AngleFactor = 2f;

		public override void OnThresholdsChanged()
		{
			_BlendFactorsAreDirty = true;
			base.OnThresholdsChanged();
		}

		protected override void ForceRecalculateWeights()
		{
			int childCount = ChildCount;
			switch (childCount)
			{
			case 0:
				return;
			case 1:
			{
				AnimancerState child = ChildStates[0];
				Playable.SetChildWeight(child, 1f);
				return;
			}
			}
			CalculateBlendFactors(childCount);
			float magnitude = Parameter.magnitude;
			float num = 0f;
			float[] temporaryFloatArray = ManualMixerState.GetTemporaryFloatArray(childCount);
			for (int i = 0; i < childCount; i++)
			{
				_ = ChildStates[i];
				Vector2[] array = _BlendFactors[i];
				Vector2 threshold = GetThreshold(i);
				float num2 = _ThresholdMagnitudes[i];
				float num3 = magnitude - num2;
				float y = SignedAngle(threshold, Parameter) * 2f;
				float num4 = 1f;
				for (int j = 0; j < childCount; j++)
				{
					if (j != i)
					{
						float num5 = (_ThresholdMagnitudes[j] + num2) * 0.5f;
						Vector2 lhs = new Vector2(num3 / num5, y);
						float num6 = 1f - Vector2.Dot(lhs, array[j]);
						if (num4 > num6)
						{
							num4 = num6;
						}
					}
				}
				if (num4 < 0.01f)
				{
					num4 = 0f;
				}
				temporaryFloatArray[i] = num4;
				num += num4;
			}
			NormalizeAndApplyWeights(num, temporaryFloatArray);
		}

		private void CalculateBlendFactors(int childCount)
		{
			if (!_BlendFactorsAreDirty)
			{
				return;
			}
			_BlendFactorsAreDirty = false;
			if (_BlendFactors == null || _BlendFactors.Length != childCount)
			{
				_ThresholdMagnitudes = new float[childCount];
				_BlendFactors = new Vector2[childCount][];
				for (int i = 0; i < childCount; i++)
				{
					_BlendFactors[i] = new Vector2[childCount];
				}
			}
			for (int j = 0; j < childCount; j++)
			{
				_ThresholdMagnitudes[j] = GetThreshold(j).magnitude;
			}
			for (int k = 0; k < childCount; k++)
			{
				Vector2[] array = _BlendFactors[k];
				Vector2 threshold = GetThreshold(k);
				float num = _ThresholdMagnitudes[k];
				for (int l = 0; l < childCount; l++)
				{
					if (k != l)
					{
						Vector2 threshold2 = GetThreshold(l);
						float num2 = _ThresholdMagnitudes[l];
						float num3 = (num + num2) * 0.5f;
						float num4 = num2 - num;
						float num5 = SignedAngle(threshold, threshold2);
						Vector2 vector = new Vector2(num4 / num3, num5 * 2f);
						vector /= vector.sqrMagnitude;
						array[l] = vector;
						_BlendFactors[l][k] = -vector;
					}
				}
			}
		}

		private static float SignedAngle(Vector2 a, Vector2 b)
		{
			if ((a.x == 0f && a.y == 0f) || (b.x == 0f && b.y == 0f))
			{
				return 0f;
			}
			return Mathf.Atan2(a.x * b.y - a.y * b.x, a.x * b.x + a.y * b.y);
		}

		public override AnimancerState Clone(CloneContext context)
		{
			DirectionalMixerState directionalMixerState = new DirectionalMixerState();
			directionalMixerState.CopyFrom(this, context);
			return directionalMixerState;
		}

		public sealed override void CopyFrom(Vector2MixerState copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(DirectionalMixerState copyFrom, CloneContext context)
		{
			_ThresholdMagnitudes = copyFrom._ThresholdMagnitudes;
			_BlendFactorsAreDirty = copyFrom._BlendFactorsAreDirty;
			if (!_BlendFactorsAreDirty)
			{
				_BlendFactors = copyFrom._BlendFactors;
			}
			base.CopyFrom(copyFrom, context);
		}
	}
}
