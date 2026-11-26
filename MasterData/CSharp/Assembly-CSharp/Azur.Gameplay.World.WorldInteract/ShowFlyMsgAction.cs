using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.WorldInteract;

public class ShowFlyMsgAction : WorldInteractActionBase
{
	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		WorldInteractData data = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey(data.overrideParam);
		}
	}
}
