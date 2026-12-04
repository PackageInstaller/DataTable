using CSnap.HFSM;

namespace CustomGamePlay;

public class AdditiveMoveFSM : StateMachine<byte>
{
	public AdditiveMoveFSM()
		: base(false, false)
	{
	}
}
