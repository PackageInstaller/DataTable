namespace Animancer
{
	public class CartesianMixerState : Vector2MixerState, ICopyable<CartesianMixerState>
	{
		private Vector2[][] _BlendFactors;

		private bool _BlendFactorsAreDirty = true;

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
				Playable.SetChildWeight(ChildStates[0], 1f);
				return;
			}
			CalculateBlendFactors(childCount);
			float num = 0f;
			float[] temporaryFloatArray = ManualMixerState.GetTemporaryFloatArray(childCount);
			for (int i = 0; i < childCount; i++)
			{
				_ = ChildStates[i];
				Vector2[] array = _BlendFactors[i];
				Vector2 threshold = GetThreshold(i);
				Vector2 lhs = Parameter - threshold;
				float num2 = 1f;
				for (int j = 0; j < childCount; j++)
				{
					if (j != i)
					{
						float num3 = 1f - Vector2.Dot(lhs, array[j]);
						if (num2 > num3)
						{
							num2 = num3;
						}
					}
				}
				if (num2 < 0.01f)
				{
					num2 = 0f;
				}
				temporaryFloatArray[i] = num2;
				num += num2;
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
			if (AnimancerUtilities.SetLength(ref _BlendFactors, childCount))
			{
				for (int i = 0; i < childCount; i++)
				{
					_BlendFactors[i] = new Vector2[childCount];
				}
			}
			for (int j = 0; j < childCount; j++)
			{
				Vector2[] array = _BlendFactors[j];
				Vector2 threshold = GetThreshold(j);
				for (int k = j + 1; k < childCount; k++)
				{
					Vector2 vector = GetThreshold(k) - threshold;
					vector /= vector.sqrMagnitude;
					array[k] = vector;
					_BlendFactors[k][j] = -vector;
				}
			}
		}

		public override AnimancerState Clone(CloneContext context)
		{
			CartesianMixerState cartesianMixerState = new CartesianMixerState();
			cartesianMixerState.CopyFrom(this, context);
			return cartesianMixerState;
		}

		public sealed override void CopyFrom(Vector2MixerState copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(CartesianMixerState copyFrom, CloneContext context)
		{
			_BlendFactorsAreDirty = copyFrom._BlendFactorsAreDirty;
			if (!_BlendFactorsAreDirty)
			{
				_BlendFactors = copyFrom._BlendFactors;
			}
			base.CopyFrom(copyFrom, context);
		}
	}
}
