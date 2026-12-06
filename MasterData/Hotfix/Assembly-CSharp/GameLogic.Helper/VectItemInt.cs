using GameLogic.Data;

namespace GameLogic.Helper;

public class VectItemInt
{
	public GameData_Item item;

	public int count;

	public static VectItemInt zero => new VectItemInt(null, 0);

	public VectItemInt(GameData_Item itemData, int count)
	{
		item = itemData;
		this.count = count;
	}
}
