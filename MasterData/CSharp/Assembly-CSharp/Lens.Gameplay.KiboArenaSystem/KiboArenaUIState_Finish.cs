using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.PetDuelArena;

namespace Lens.Gameplay.KiboArenaSystem;

public class KiboArenaUIState_Finish : IState<EKiboArenaSystemUIState>
{
	public EKiboArenaSystemUIState StateType => EKiboArenaSystemUIState.Finish;

	public bool CanEnter(EKiboArenaSystemUIState fromState, VarList args)
	{
		return true;
	}

	public bool CanExit(EKiboArenaSystemUIState toState, VarList args)
	{
		return false;
	}

	public void OnEnter(VarList args)
	{
		UIManager.Close<pagePetDuelExit>();
		UIManager.Close<pagePetDuelExitFull>();
	}

	public void OnExit(VarList args)
	{
	}

	public void OnUpdate()
	{
	}

	public void OnDispose()
	{
	}
}
