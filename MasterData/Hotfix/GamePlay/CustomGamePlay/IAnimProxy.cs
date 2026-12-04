namespace CustomGamePlay;

public interface IAnimProxy
{
	void RequestChangeAnimState(EAnimState animState);

	void ResetAnimState()
	{
		RequestChangeAnimState(EAnimState.Normal);
	}
}
