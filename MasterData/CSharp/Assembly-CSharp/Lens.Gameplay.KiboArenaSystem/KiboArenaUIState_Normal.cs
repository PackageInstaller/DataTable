using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.KiboArenaSystem;

public class KiboArenaUIState_Normal : IState<EKiboArenaSystemUIState>
{
	public EKiboArenaSystemUIState StateType => EKiboArenaSystemUIState.Normal;

	public bool CanEnter(EKiboArenaSystemUIState fromState, VarList args)
	{
		return true;
	}

	public bool CanExit(EKiboArenaSystemUIState toState, VarList args)
	{
		return true;
	}

	public void OnEnter(VarList args)
	{
		if (!AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			InputManager.SetInputmap(EInputMapType.KiBoDuelMap, enableUI: true);
			Page page = UIManager.GetPage("pagePetDuel");
			if (page != null)
			{
				page.overrideInputMap = EInputMapType.KiBoDuelMap;
			}
		}
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.EnterNormal);
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			(CameraManager.GetTactics(ECameraType.BirdViewRotateNew) as BirdViewRotateNewCameraTacticsManager)?.SetIgnoreMovementInput(ignore: false);
		}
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
