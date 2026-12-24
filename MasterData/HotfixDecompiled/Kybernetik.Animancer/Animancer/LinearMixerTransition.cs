namespace Animancer
{
	[Serializable]
	public class LinearMixerTransition : MixerTransition<LinearMixerState, float>, ICopyable<LinearMixerTransition>
	{
		[Tooltip("Should setting the Parameter above the highest threshold increase the Speed of the mixer proportionally?")]
		[SerializeField]
		private bool _ExtrapolateSpeed = true;

		[Tooltip("[Optional] The mixer's parameter will be controlled by the Animancer parameter with this name")]
		[SerializeField]
		private StringAsset _ParameterName;

		public ref bool ExtrapolateSpeed => ref _ExtrapolateSpeed;

		public ref StringAsset ParameterName => ref _ParameterName;

		public override bool IsValid
		{
			get
			{
				if (!base.IsValid)
				{
					return false;
				}
				float num = float.NegativeInfinity;
				float[] thresholds = Thresholds;
				foreach (float num2 in thresholds)
				{
					if (num2 < num)
					{
						return false;
					}
					num = num2;
				}
				return true;
			}
		}

		public override LinearMixerState CreateState()
		{
			State = new LinearMixerState
			{
				ParameterName = ParameterName
			};
			InitializeState();
			return State;
		}

		public override void Apply(AnimancerState state)
		{
			base.Apply(state);
			State.ExtrapolateSpeed = _ExtrapolateSpeed;
		}

		public void SortByThresholds()
		{
			int num = Thresholds.Length;
			if (num <= 1)
			{
				return;
			}
			int num2 = Speeds.Length;
			int num3 = SynchronizeChildren.Length;
			float num4 = Thresholds[0];
			for (int i = 1; i < num; i++)
			{
				float num5 = Thresholds[i];
				if (num5 >= num4)
				{
					num4 = num5;
					continue;
				}
				Thresholds.Swap(i, i - 1);
				Animations.Swap(i, i - 1);
				if (i < num2)
				{
					Speeds.Swap(i, i - 1);
				}
				if (i == num3 && !SynchronizeChildren[i - 1])
				{
					bool[] array = SynchronizeChildren;
					Array.Resize(ref array, ++num3);
					array[i - 1] = true;
					array[i] = false;
					SynchronizeChildren = array;
				}
				else if (i < num3)
				{
					SynchronizeChildren.Swap(i, i - 1);
				}
				if (i == 1)
				{
					i = 0;
					num4 = float.NegativeInfinity;
				}
				else
				{
					i -= 2;
					num4 = Thresholds[i];
				}
			}
		}

		public override Transition<LinearMixerState> Clone(CloneContext context)
		{
			return new LinearMixerTransition();
		}

		public sealed override void CopyFrom(MixerTransition<LinearMixerState, float> copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(LinearMixerTransition copyFrom, CloneContext context)
		{
			base.CopyFrom(copyFrom, context);
			if (copyFrom == null)
			{
				_ExtrapolateSpeed = true;
				return;
			}
			_ExtrapolateSpeed = copyFrom._ExtrapolateSpeed;
			_ParameterName = copyFrom._ParameterName;
		}
	}
}
