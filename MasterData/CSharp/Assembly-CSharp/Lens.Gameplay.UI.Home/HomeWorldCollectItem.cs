using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeWorldCollectItem : IStoreData<CollectItem>
{
	public int ItemId { get; private set; }

	public int ItemType { get; private set; }

	public int ItemNum { get; private set; }

	public int SourceProductId { get; private set; }

	public int SortArg1 { get; private set; }

	public int SortArg2 { get; private set; }

	public void Populate(CollectItem data)
	{
		if (data != null)
		{
			ItemId = (int)data.itemId;
			ItemType = (int)data.itemType;
			ItemNum = (int)data.itemNum;
			SourceProductId = (int)data.sourceProductId;
			SortArg1 = (int)data.sortArg1;
			SortArg2 = (int)data.sortArg2;
		}
	}
}
