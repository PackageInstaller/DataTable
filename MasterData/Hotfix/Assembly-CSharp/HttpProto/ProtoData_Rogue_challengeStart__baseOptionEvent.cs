using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Rogue_challengeStart__baseOptionEvent
{
	public int ID;

	public int eventType;

	public int todoState;

	public int currentTodoID;

	public ProtoData_Rogue_challengeStart__baseOptionEventTodo[] todoList;
}
