namespace Azur.Gameplay.UI;

public class PageTaskSubmitOptions : UIOptions
{
	public int taskId;

	public int nodeId;

	public long npcId;

	public override void OnReset()
	{
		taskId = 0;
		nodeId = 0;
		npcId = 0L;
	}
}
