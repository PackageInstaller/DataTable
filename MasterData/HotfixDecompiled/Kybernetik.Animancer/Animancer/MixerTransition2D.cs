namespace Animancer
{
	[Serializable]
	public class MixerTransition2D : MixerTransition<Vector2MixerState, Vector2>, ICopyable<MixerTransition2D>
	{
		public enum MixerType
		{
			Cartesian,
			Directional
		}

		[SerializeField]
		private MixerType _Type;

		public const string TypeField = "_Type";

		[SerializeField]
		[Tooltip("[Optional] The mixer's parameter will be controlled by the Animancer parameter with this name")]
		private StringAsset _ParameterNameX;

		[SerializeField]
		[Tooltip("[Optional] The mixer's parameter will be controlled by the Animancer parameter with this name")]
		private StringAsset _ParameterNameY;

		public ref MixerType Type => ref _Type;

		public ref StringAsset ParameterNameX => ref _ParameterNameX;

		public ref StringAsset ParameterNameY => ref _ParameterNameY;

		public override Vector2MixerState CreateState()
		{
			State = _Type switch
			{
				MixerType.Cartesian => (Vector2MixerState)new CartesianMixerState(), 
				MixerType.Directional => new DirectionalMixerState(), 
				_ => throw new ArgumentOutOfRangeException("_Type"), 
			};
			State.ParameterNameX = ParameterNameX;
			State.ParameterNameY = ParameterNameY;
			InitializeState();
			return State;
		}

		public override Transition<Vector2MixerState> Clone(CloneContext context)
		{
			return new MixerTransition2D();
		}

		public sealed override void CopyFrom(MixerTransition<Vector2MixerState, Vector2> copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(MixerTransition2D copyFrom, CloneContext context)
		{
			base.CopyFrom(copyFrom, context);
			if (copyFrom == null)
			{
				_Type = MixerType.Cartesian;
				return;
			}
			_Type = copyFrom._Type;
			_ParameterNameX = copyFrom._ParameterNameX;
			_ParameterNameY = copyFrom._ParameterNameY;
		}
	}
}
