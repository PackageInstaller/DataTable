using CSnap.Core;

namespace CustomGamePlay;

public class S2CMatchPhaseChangeReliableMsg : BaseReliableMsg
{
	public EGameMatchPhase OldMatchPhase;

	public EGameMatchPhase NewMatchPhase;

	public override void OnReset()
	{
		OldMatchPhase = EGameMatchPhase.kInvaidMathPhase;
		NewMatchPhase = EGameMatchPhase.kInvaidMathPhase;
	}
}
