using CSnap.Core;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("Bot事件", 0)]
[Category("行为树/Bot")]
public class BTCT_GetBotEvent : BT_ConditionTask
{
	public BBParameter<int> EventType;

	public BBParameter<Vector3> Position;

	protected override bool OnCheck()
	{
		BotTagComponent component = Context.OwnerEntity.GetComponent<BotTagComponent, Game>();
		if (component != null && component.botEvents.Count > 0)
		{
			int index = component.botEvents.Count - 1;
			AIBotEvent aIBotEvent = component.botEvents.get_Item(index);
			Entity entity = Context.AttachedEntityWorld.GetEntity(aIBotEvent.sender);
			if (entity == null || PawnUtil.IsDead(entity))
			{
				component.botEvents.RemoveAt(index);
				EventType.value = 0;
				return false;
			}
			EventType.value = (int)aIBotEvent.type;
			Position.value = aIBotEvent.position.ToVector3();
			component.botEvents.Clear();
			return true;
		}
		EventType.value = 0;
		return false;
	}
}
