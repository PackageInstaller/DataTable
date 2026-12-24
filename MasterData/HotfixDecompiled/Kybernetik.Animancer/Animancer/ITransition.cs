namespace Animancer
{
	public interface ITransition : IHasKey, IPolymorphic
	{
		float FadeDuration { get; }

		FadeMode FadeMode { get; }

		AnimancerState CreateState();

		void Apply(AnimancerState state);
	}
}
