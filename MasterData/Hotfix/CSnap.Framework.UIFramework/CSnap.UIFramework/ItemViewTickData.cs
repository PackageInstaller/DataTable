namespace CSnap.UIFramework;

public class ItemViewTickData
{
	public int interval;

	public int curTick;

	public IUIItemView itemView;

	public uint updateId;

	public ItemViewTickData(IUIItemView item, int tick)
	{
		interval = tick;
		itemView = item;
		curTick = 0;
	}
}
