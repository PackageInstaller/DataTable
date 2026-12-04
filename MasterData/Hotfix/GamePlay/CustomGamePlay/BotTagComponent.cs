using System.Collections.Generic;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class BotTagComponent : BaseComponent
{
	[DontSerialize]
	public uint attackerId;

	[DontSerialize]
	public uint attackedFrmae;

	[DontSerialize]
	public AiAttr aiAttr;

	[DontSerialize]
	public List<AIBotEvent> botEvents = new List<AIBotEvent>(16);

	public void AddBotEvent(AIBotEvent botEvent)
	{
		if (botEvents.Count >= botEvents.Capacity)
		{
			botEvents.RemoveRange(0, botEvents.Count - botEvents.Capacity + 1);
		}
		if (botEvents.Contains(botEvent))
		{
			botEvents.Remove(botEvent);
		}
		botEvents.Add(botEvent);
	}

	public void Clear()
	{
		attackerId = 0u;
		attackedFrmae = 0u;
		botEvents.Clear();
	}

	public override void OnReset()
	{
		aiAttr = null;
		attackerId = 0u;
		attackedFrmae = 0u;
		botEvents.Clear();
	}
}
