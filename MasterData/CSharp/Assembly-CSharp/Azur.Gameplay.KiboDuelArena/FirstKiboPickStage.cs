using AK.Wwise;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.KiboDuelArena;

public class FirstKiboPickStage : BaseStage
{
	public override EKiboDuelStageType StageType => EKiboDuelStageType.FirstKiboPick;

	public override void OnEnter()
	{
		base.OnEnter();
		PerformFirstKiboPick();
	}

	private void PerformFirstKiboPick()
	{
		AzurWorld.KiboArenaSystemMgr.ChangeToInitPickState();
		AudioManager.Play("Play_Music_GamePlay_Qibo_Ring_PVP_InGame");
	}
}
