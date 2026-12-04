namespace CSnap.Client;

public interface IAnimationEvent
{
	void OnAnimationState(int state);

	void OnAnimationStateEnd(int state);
}
