using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldElapse;

public class ElapseTaskController : ElapseControllerBase
{
	public override void OnCreate()
	{
	}

	public override void OnTranslate(EElapseTranslateEvent translate)
	{
		if (EElapseTranslateEvent.ChangeTargetState == translate)
		{
			TranslateEffect();
		}
	}

	public override void OnUpdate()
	{
	}

	public override void OnDestroy()
	{
	}

	public void TranslateEffect()
	{
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskLogicRunningStaticChange);
	}
}
