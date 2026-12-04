using CSnap.UIFramework;

namespace CSnap.Client;

public class ItemBoxTimeDetailsSlot : IParameterData
{
	public int slot;

	public ItemBoxTimeDetailsSlot(int slot)
	{
		this.slot = slot;
	}
}
