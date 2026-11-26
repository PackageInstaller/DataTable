using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class PlayableGuideTriggerAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		WorldInteractData data = Data;
		switch (reason)
		{
		case WorldInteractActionInvoker.InteractReason.Enter:
		{
			int result = -1;
			int.TryParse(data.overrideParam?.Trim(), out result);
			if (result > 0)
			{
				TriggerGuideParamEventArgs e = ClassManager.Get<TriggerGuideParamEventArgs>();
				e.guideParams.Add(new GuideParam
				{
					type = 1006,
					param = result.ToString()
				});
				ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
				ClassManager.Free(e);
			}
			break;
		}
		case WorldInteractActionInvoker.InteractReason.BtnClick:
		case WorldInteractActionInvoker.InteractReason.Leave:
			break;
		}
	}
}
