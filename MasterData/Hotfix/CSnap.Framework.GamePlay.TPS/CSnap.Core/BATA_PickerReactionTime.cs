using CustomGamePlay;
using ParadoxNotion;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot PickerReactionTime", 0)]
[Category("行为树/Bot")]
public class BATA_PickerReactionTime : BT_ActionTask
{
	public CompactStatus finishStatus = CompactStatus.Success;

	private BotPerceptionComponent botPerceptionComponent;

	protected override void OnExecute()
	{
		base.OnExecute();
		botPerceptionComponent = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
		if (botPerceptionComponent == null)
		{
			EndAction(success: false);
		}
	}

	protected override void OnUpdate()
	{
		if (botPerceptionComponent == null)
		{
			EndAction(success: false);
		}
		else if (elapsedTime >= botPerceptionComponent.BotProfiler.ReactionTime)
		{
			EndAction(finishStatus == CompactStatus.Success);
		}
	}
}
