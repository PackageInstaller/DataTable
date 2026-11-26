namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public interface ITransition
{
	Transition AddTransition(object to);

	Transition AddExitTransition(object to);

	void RemoveTransition(Transition transition);

	void RemoveTransition(object to);

	void MoveTransition(Transition transition, int toIndex);
}
