using GameLogic.Data;

namespace GameLogic.Helper;

public class VectItemIntInt
{
	public GameData_Item item;

	public int own;

	public int count;

	public static VectItemIntInt zero => new VectItemIntInt(null, 0, 0);

	public VectItemIntInt(GameData_Item itemData, int own, int count)
	{
		item = itemData;
		this.own = own;
		this.count = count;
	}
}
