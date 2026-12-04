using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 战术撤退", 0)]
[Category("行为树/Bot")]
public class BATA_TacticalRetreat : BTAT_MoveToNearestHealthRecover
{
	public BBParameter<int> targetEntityId;

	protected override void OnExecute()
	{
		base.OnExecute();
		Context.AICommand?.SetRotateMode(AIRotationMode.Aiming, (uint)targetEntityId.value);
	}

	protected override void OnUpdate()
	{
		Context.AICommand?.SetRotateMode(AIRotationMode.Aiming, (uint)targetEntityId.value);
		base.OnUpdate();
	}

	protected override void OnStop(bool interrupted)
	{
		base.OnStop();
		Context.AICommand?.SetRotateMode(AIRotationMode.Velocity);
		BotPerceptionComponent botPerceptionComponent = Context.OwnerEntity?.GetComponent<BotPerceptionComponent, Game>();
		if (botPerceptionComponent != null && !interrupted)
		{
			botPerceptionComponent.ActionType = AIActionType.Combat;
		}
	}
}
