namespace Lens.Gameplay.Modules.BigWorld;

public class WaitForSeconds : YieldInstruction
{
	public int time;

	public WaitForSeconds()
	{
	}

	public WaitForSeconds(int time)
	{
		this.time = time;
	}
}
