namespace CustomGamePlay;

public class PayloadPlayerPermanentStaticsDetail
{
	public uint PlayerEntityId;

	public float firstInAreaTime = -1f;

	public int DeadInBoundary;

	public PayloadPlayerPermanentStaticsDetail(uint _playerEntityId)
	{
		PlayerEntityId = _playerEntityId;
	}
}
