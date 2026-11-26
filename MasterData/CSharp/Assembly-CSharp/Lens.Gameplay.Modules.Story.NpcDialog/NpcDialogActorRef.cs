namespace Lens.Gameplay.Modules.Story.NpcDialog;

public struct NpcDialogActorRef
{
	public int taskId;

	public long npcId;

	public bool IsMainPlayer
	{
		get
		{
			if (taskId == 0)
			{
				return npcId == 0;
			}
			return false;
		}
	}

	public bool IsTaskNpc => taskId != 0;
}
