using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgEquipStar
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public int ItemId { get; private set; }

	public int Star { get; private set; }

	public IReadOnlyList<int> AttTypes { get; private set; }

	public IReadOnlyList<int> AttValues { get; private set; }

	public IReadOnlyList<float> DeltaAttrValues { get; private set; }

	public IReadOnlyList<int> SkillIds { get; private set; }

	public int CostBasicEquipNum { get; private set; }

	public IReadOnlyList<int> CostItems { get; private set; }

	public string Story { get; private set; }

	public IReadOnlyList<int> RebornCostItems { get; private set; }

	private CfgEquipStar(ByteBuf _buf, _TbCommonEquipStar _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		ItemId = _buf.ReadInt();
		Star = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		AttTypes = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		AttValues = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		DeltaAttrValues = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		SkillIds = _commonData._field3.get_Item(index4);
		CostBasicEquipNum = _buf.ReadInt();
		int index5 = _buf.ReadInt() - 1;
		CostItems = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		Story = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		RebornCostItems = _commonData._field6.get_Item(index7);
	}

	internal static CfgEquipStar DeserializeCfgEquipStar(ByteBuf _buf, _TbCommonEquipStar _commonData)
	{
		return new CfgEquipStar(_buf, _commonData);
	}
}
