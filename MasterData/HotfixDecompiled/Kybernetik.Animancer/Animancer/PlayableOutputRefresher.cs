namespace Animancer
{
	public struct PlayableOutputRefresher
	{
		public PlayableOutput Output { get; set; }

		public Playable Root { get; set; }

		public PlayableOutputRefresher(PlayableOutput output)
		{
			Output = output;
			Root = Output.GetSourcePlayable();
		}

		public PlayableOutputRefresher(AnimancerGraph animancer)
			: this(animancer.Output)
		{
		}

		public readonly void Refresh()
		{
			Output.SetSourcePlayable(Root);
		}

		public void OnSourcePlayableChanged()
		{
			Root = Output.GetSourcePlayable();
		}
	}
}
