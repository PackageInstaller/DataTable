using System;
using Azur.Gameplay.Units.World;

namespace Azur.Gameplay.Task.TaskEventRegisterData;

public class RegistEventData
{
	public long npcId;

	public int sceneId;

	public int eventId;

	public int nodeId;

	public int index;

	public int taskId;

	public bool rangeCheck;

	public int rangeLength;

	public string btnText;

	public bool useInteractIcon;

	public bool allowBattleInteract;

	public int registerSid;

	public Action<bool> eventFunc;

	public Action<WorldUnit, bool> handlFunc;

	public Action<int> interactAddCb;

	public bool suspendInteractRegister;

	private int m_CustomId;

	public Action specialEventFunc;

	public int customId
	{
		get
		{
			return m_CustomId;
		}
		set
		{
			m_CustomId = value;
		}
	}

	public void Reset()
	{
		npcId = 0L;
		eventId = 0;
		nodeId = 0;
		index = 0;
		taskId = 0;
		rangeCheck = false;
		rangeLength = 0;
		btnText = string.Empty;
		useInteractIcon = false;
		allowBattleInteract = false;
		registerSid = 0;
		customId = int.MaxValue;
		eventFunc = null;
		specialEventFunc = null;
		handlFunc = null;
		interactAddCb = null;
		suspendInteractRegister = false;
	}
}
