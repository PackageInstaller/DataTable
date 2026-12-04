using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgGift
{
	public int Id { get; private set; }

	public int ItemId { get; private set; }

	public int Favor { get; private set; }

	public IReadOnlyList<int> SpecificSoul { get; private set; }

	public IReadOnlyList<int> Inclination { get; private set; }

	public IReadOnlyList<int> SoulId { get; private set; }

	public IReadOnlyList<IReadOnlyList<int>> Condition { get; private set; }

	private CfgGift(ByteBuf _buf, _TbCommonGift _commonData)
	{
		Id = _buf.ReadInt();
		ItemId = _buf.ReadInt();
		Favor = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		SpecificSoul = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Inclination = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		SoulId = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		Condition = _commonData._field3.get_Item(index4);
	}

	internal static CfgGift DeserializeCfgGift(ByteBuf _buf, _TbCommonGift _commonData)
	{
		return new CfgGift(_buf, _commonData);
	}
}
