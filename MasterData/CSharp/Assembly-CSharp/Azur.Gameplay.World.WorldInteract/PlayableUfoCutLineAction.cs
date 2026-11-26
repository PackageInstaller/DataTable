using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;

namespace Azur.Gameplay.World.WorldInteract;

public class PlayableUfoCutLineAction : WorldInteractActionBase
{
	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		WorldInteractData data = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPlayableUfoCutLine, VarList.Get() < data.sId);
		}
	}
}
