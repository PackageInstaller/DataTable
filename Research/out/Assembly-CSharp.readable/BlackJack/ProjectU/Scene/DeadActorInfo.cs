namespace BlackJack.ProjectU.Scene;

public struct DeadActorInfo
{
	public int actorId;

	public int efxDelayTimerId;

	public int removeDelayTimerId;

	public int efxPlayEndTimerId;

	public bool IsEmpty()
	{
		if (efxDelayTimerId < 0 && removeDelayTimerId < 0)
		{
			return efxPlayEndTimerId < 0;
		}
		return false;
	}
}
