namespace Animancer
{
	public interface ITransition<out TState> : ITransition, IHasKey, IPolymorphic where TState : AnimancerState
	{
		TState State { get; }

		new TState CreateState();
	}
}
