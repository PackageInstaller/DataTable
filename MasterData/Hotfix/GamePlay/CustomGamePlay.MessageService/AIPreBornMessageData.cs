using System;

namespace CustomGamePlay.MessageService;

[Obsolete]
public class AIPreBornMessageData : EventMessage
{
	public uint EntityID;

	public string EventName;

	public int MonsterInstanceId;

	public AIPreBornMessageData(uint id, object sender, uint _entityID, string _eventName, int _monsterInstanceId)
		: base(id, sender)
	{
		EntityID = _entityID;
		EventName = _eventName;
		MonsterInstanceId = _monsterInstanceId;
	}
}
