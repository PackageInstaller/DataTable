namespace CSnap.UIFramework;

public class UIComponentTickData
{
	public int interval;

	public int curTick;

	public IUIComponent uiComponent;

	public uint updateId;

	public UIComponentTickData(IUIComponent item, int tick)
	{
		interval = tick;
		uiComponent = item;
		curTick = 0;
	}
}
