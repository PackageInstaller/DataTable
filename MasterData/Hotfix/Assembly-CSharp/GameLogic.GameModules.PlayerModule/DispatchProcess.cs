namespace GameLogic.GameModules.PlayerModule;

public class DispatchProcess
{
	public long startAt;

	public string id;

	public int time;

	public DispatchProcess(long startAt, string id, int time)
	{
		this.startAt = startAt;
		this.id = id;
		this.time = time;
	}
}
