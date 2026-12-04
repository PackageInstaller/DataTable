using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgShop
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public string EngName { get; private set; }

	public int FunctionOpen { get; private set; }

	public int Type { get; private set; }

	public int ShowType { get; private set; }

	public IReadOnlyList<int> ShowCost { get; private set; }

	public int npcGroupId { get; private set; }

	public IReadOnlyList<int> RefreshTime { get; private set; }

	public int FreeRefreshNumber { get; private set; }

	public int ItemRefreshNumber { get; private set; }

	public IReadOnlyList<int> ItemRefreshCost { get; private set; }

	public int PayRefreshNumber { get; private set; }

	public IReadOnlyList<int> PayRefreshCost { get; private set; }

	public int Timelast { get; private set; }

	public IReadOnlyList<int> GoodsLibraryId { get; private set; }

	private CfgShop(ByteBuf _buf, _TbCommonShop _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		EngName = TableCenter.GetI18NText(_buf.ReadInt());
		FunctionOpen = _buf.ReadInt();
		Type = _buf.ReadInt();
		ShowType = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		ShowCost = _commonData._field0.get_Item(index);
		npcGroupId = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		RefreshTime = _commonData._field1.get_Item(index2);
		FreeRefreshNumber = _buf.ReadInt();
		ItemRefreshNumber = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		ItemRefreshCost = _commonData._field2.get_Item(index3);
		PayRefreshNumber = _buf.ReadInt();
		int index4 = _buf.ReadInt() - 1;
		PayRefreshCost = _commonData._field3.get_Item(index4);
		Timelast = _buf.ReadInt();
		int index5 = _buf.ReadInt() - 1;
		GoodsLibraryId = _commonData._field4.get_Item(index5);
	}

	internal static CfgShop DeserializeCfgShop(ByteBuf _buf, _TbCommonShop _commonData)
	{
		return new CfgShop(_buf, _commonData);
	}
}
