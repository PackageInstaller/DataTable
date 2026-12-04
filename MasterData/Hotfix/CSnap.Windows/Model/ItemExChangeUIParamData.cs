using CSnap.UIFramework;

namespace Model;

public class ItemExChangeUIParamData : IParameterData
{
	public int itemId;

	public int diff;

	public ItemExChangeUIParamData(int itemId, int diff = 0)
	{
		this.itemId = itemId;
		this.diff = diff;
	}
}
