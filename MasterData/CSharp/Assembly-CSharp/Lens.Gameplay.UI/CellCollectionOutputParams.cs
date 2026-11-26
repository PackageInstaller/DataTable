namespace Lens.Gameplay.UI;

public struct CellCollectionOutputParams(int index, int product_id, int itemType, int itemId, int num)
{
	public int index = index;

	public int productId = product_id;

	public int itemType = itemType;

	public int itemId = itemId;

	public int num = num;

	public bool playAnim = true;
}
