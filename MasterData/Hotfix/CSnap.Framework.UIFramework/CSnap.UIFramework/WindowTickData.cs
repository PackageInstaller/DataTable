namespace CSnap.UIFramework;

public class WindowTickData
{
	public int interval;

	public int curTick;

	public IUIScreenController screenController;

	public WindowTickData(IUIScreenController ctl, int tick)
	{
		interval = tick;
		screenController = ctl;
		curTick = 0;
	}
}
