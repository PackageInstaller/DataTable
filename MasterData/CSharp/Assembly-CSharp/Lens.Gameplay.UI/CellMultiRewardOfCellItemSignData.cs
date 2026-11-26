using Azur.Gameplay.Table;
using XLua;

namespace Lens.Gameplay.UI;

public class CellMultiRewardOfCellItemSignData
{
	public int ClickedCellItemSignIndex;

	public bool IsCanReceiveReward;

	public int ItemType;

	public int ItemId;

	public int ItemNum;

	public LuaTable ItemConfigLuaTable;

	public TDGameEventsDayAttendance TdGameEventsDayAttendance;

	public void Dispose()
	{
		ItemConfigLuaTable.Dispose();
		ItemConfigLuaTable = null;
	}
}
