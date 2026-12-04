using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgGachaPoolEvent
{
	private string _Prefab_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Prefab { get; private set; }

	public IReadOnlyList<int> Rewards { get; private set; }

	public IReadOnlyList<int> CostPayPoint { get; private set; }

	public IReadOnlyList<int> CostItem { get; private set; }

	public IReadOnlyList<int> CostNum { get; private set; }

	public int RefreshPayPoint { get; private set; }

	public int WeightBonus { get; private set; }

	public string Desc { get; private set; }

	public string Prefab_fullPath => _Prefab_fullPath ?? (_Prefab_fullPath = "Res/03_Prefabs/UI/Activity/" + Prefab + ".prefab");

	private CfgGachaPoolEvent(ByteBuf _buf, _TbCommonGachaPoolEvent _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Prefab = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Rewards = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		CostPayPoint = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		CostItem = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		CostNum = _commonData._field4.get_Item(index5);
		RefreshPayPoint = _buf.ReadInt();
		WeightBonus = _buf.ReadInt();
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgGachaPoolEvent DeserializeCfgGachaPoolEvent(ByteBuf _buf, _TbCommonGachaPoolEvent _commonData)
	{
		return new CfgGachaPoolEvent(_buf, _commonData);
	}
}
