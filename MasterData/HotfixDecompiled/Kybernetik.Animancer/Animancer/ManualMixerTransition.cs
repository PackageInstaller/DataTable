namespace Animancer
{
	[Serializable]
	public class ManualMixerTransition : ManualMixerTransition<ManualMixerState>, ICopyable<ManualMixerTransition>
	{
		public override ManualMixerState CreateState()
		{
			State = new ManualMixerState();
			InitializeState();
			return State;
		}

		public override Transition<ManualMixerState> Clone(CloneContext context)
		{
			return new ManualMixerTransition();
		}

		public sealed override void CopyFrom(ManualMixerTransition<ManualMixerState> copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(ManualMixerTransition copyFrom, CloneContext context)
		{
			base.CopyFrom(copyFrom, context);
		}
	}
}
