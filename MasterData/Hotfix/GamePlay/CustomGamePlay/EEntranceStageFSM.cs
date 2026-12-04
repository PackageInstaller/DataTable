using CSnap.HFSM;

namespace CustomGamePlay;

public class EEntranceStageFSM : StateMachine<byte>
{
	public EEntranceStageFSM()
		: base(false, false)
	{
	}
}
