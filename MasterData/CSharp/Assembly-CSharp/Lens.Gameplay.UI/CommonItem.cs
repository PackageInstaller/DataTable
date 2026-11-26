using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class CommonItem : IStoreData<Protocal.Cs.CommonItem>
{
	public uint itemId;

	public uint itemNum;

	public uint itemType;

	public ulong guid;

	public uint sortArg1;

	public uint sortArg2;

	public uint src;

	public uint[] exts;

	public bool fullResonance;

	public List<Protocal.Cs.CommonItem> varitems;

	public List<Protocal.Cs.CommonItem> displayItems;

	public void Populate(Protocal.Cs.CommonItem data)
	{
		itemId = data.itemid;
		itemNum = data.itemnum;
		itemType = data.itemtype;
		guid = data.guid;
		sortArg1 = data.sortArg1;
		sortArg2 = data.sortArg2;
		src = data.src;
		exts = data.exts;
		fullResonance = data.fullResonance;
		varitems = data.varitems;
		displayItems = data.displayItems;
	}
}
