using CSnap.HFSM;

namespace CustomGamePlay;

public class MovementFSM : StateMachine<byte>
{
	public MovementFSM()
		: base(false, false)
	{
	}
}
