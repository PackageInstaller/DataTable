using System.Collections.Generic;
using Azur.Gameplay.Task.TaskEventRegisterData;
using Lens.Framework;

namespace Azur.Gameplay.Task;

public class TaskNPCOpRecord : IClass
{
	public long npcId;

	public List<ETaskOperationType> eTypes = new List<ETaskOperationType>();

	public bool isOperated;

	public int stroyId;

	public long btnId;

	public NpcDeletType npcDeletType;

	public int endNodeId;

	public RegistEventData regEventData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int sceneId { get; set; }

	public void OnReset()
	{
		npcId = 0L;
		eTypes.Clear();
		isOperated = false;
		stroyId = 0;
		endNodeId = 0;
		npcDeletType = NpcDeletType.DeactivNPC;
		regEventData = null;
	}
}
