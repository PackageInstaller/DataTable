using Azur.Gameplay.Core;
using Lens.Framework.Managers;

namespace Lens.Gameplay.DormProcess;

public class DormProcessNoUIEnvProcess : DormProcessProcess
{
	public override void OnReset()
	{
		base.OnReset();
	}

	protected override void OnStart(VarList args = null)
	{
		InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.PlayNoUIStory);
		CameraManager.SetUIVisibleByCameraCulling(b: false);
		state = EDormProcessProcessState.Ready;
	}

	public void Cleanup()
	{
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PlayNoUIStory);
		CameraManager.SetUIVisibleByCameraCulling(b: true);
		state = EDormProcessProcessState.Complete;
	}
}
