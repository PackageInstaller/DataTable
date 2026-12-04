using CSnap.HFSM;

namespace CustomGamePlay;

public class RoleStateFSM : StateMachine<byte>
{
	public RoleStateFSM()
		: base(false, false)
	{
	}
}
