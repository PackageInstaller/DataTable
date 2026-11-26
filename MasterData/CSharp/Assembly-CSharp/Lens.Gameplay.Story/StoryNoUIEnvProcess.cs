using Azur.Gameplay.Core;
using Lens.Framework.Managers;

namespace Lens.Gameplay.Story;

public class StoryNoUIEnvProcess : StoryProcess
{
	public override void OnReset()
	{
		base.OnReset();
	}

	protected override void OnStart(VarList args = null)
	{
		InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.PlayNoUIStory);
		CameraManager.SetUIVisibleByCameraCulling(b: false);
		state = EStoryProcessState.Ready;
	}

	public void Cleanup()
	{
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PlayNoUIStory);
		CameraManager.SetUIVisibleByCameraCulling(b: true);
		state = EStoryProcessState.Complete;
	}
}
