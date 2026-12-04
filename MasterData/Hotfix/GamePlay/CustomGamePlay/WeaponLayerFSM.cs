using CSnap.HFSM;

namespace CustomGamePlay;

public class WeaponLayerFSM : StateMachine<byte>
{
	public WeaponLayerFSM()
		: base(false, false)
	{
	}
}
