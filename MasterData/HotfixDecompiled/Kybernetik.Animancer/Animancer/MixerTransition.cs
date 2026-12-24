namespace Animancer
{
	[Serializable]
	public abstract class MixerTransition<TMixer, TParameter> : ManualMixerTransition<TMixer>, ICopyable<MixerTransition<TMixer, TParameter>> where TMixer : MixerState<TParameter>
	{
		[SerializeField]
		[Tooltip("The parameter values at which each of the states are used and blended")]
		private TParameter[] _Thresholds;

		public const string ThresholdsField = "_Thresholds";

		[SerializeField]
		[Tooltip("The initial parameter value to give the mixer when first created")]
		private TParameter _DefaultParameter;

		public const string DefaultParameterField = "_DefaultParameter";

		public ref TParameter[] Thresholds => ref _Thresholds;

		public ref TParameter DefaultParameter => ref _DefaultParameter;

		public override void InitializeState()
		{
			base.InitializeState();
			State.SetThresholds(_Thresholds);
			State.Parameter = _DefaultParameter;
		}

		public sealed override void CopyFrom(ManualMixerTransition<TMixer> copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(MixerTransition<TMixer, TParameter> copyFrom, CloneContext context)
		{
			base.CopyFrom(copyFrom, context);
			if (copyFrom == null)
			{
				_DefaultParameter = default;
				_Thresholds = null;
			}
			else
			{
				_DefaultParameter = copyFrom._DefaultParameter;
				AnimancerUtilities.CopyExactArray(copyFrom._Thresholds, ref _Thresholds);
			}
		}
	}
}
