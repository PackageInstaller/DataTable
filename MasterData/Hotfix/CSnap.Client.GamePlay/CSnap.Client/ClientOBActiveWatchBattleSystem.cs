using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientOBActiveWatchBattleSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, ILeaveStateSystem
{
	public override bool ExecuteInOBMode => true;

	public void EnterState()
	{
		_ = GetWorld().IsOBMode;
	}

	public void LeaveState()
	{
		_ = GetWorld().IsOBMode;
	}
}
