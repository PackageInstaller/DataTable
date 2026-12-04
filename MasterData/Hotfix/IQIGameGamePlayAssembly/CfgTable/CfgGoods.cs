using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgGoods
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public IReadOnlyList<int> ItemId { get; private set; }

	public IReadOnlyList<int> Cost { get; private set; }

	public int DoSkillAffect { get; private set; }

	public int OriginalCost { get; private set; }

	public int RandomCondition { get; private set; }

	public int UnlockCondition { get; private set; }

	public string SellTime { get; private set; }

	public bool IsLimitPurchase { get; private set; }

	public int Label { get; private set; }

	private CfgGoods(ByteBuf _buf, _TbCommonGoods _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		ItemId = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Cost = _commonData._field1.get_Item(index2);
		DoSkillAffect = _buf.ReadInt();
		OriginalCost = _buf.ReadInt();
		RandomCondition = _buf.ReadInt();
		UnlockCondition = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		SellTime = _commonData._field2.get_Item(index3);
		IsLimitPurchase = _buf.ReadBool();
		Label = _buf.ReadInt();
	}

	internal static CfgGoods DeserializeCfgGoods(ByteBuf _buf, _TbCommonGoods _commonData)
	{
		return new CfgGoods(_buf, _commonData);
	}
}
