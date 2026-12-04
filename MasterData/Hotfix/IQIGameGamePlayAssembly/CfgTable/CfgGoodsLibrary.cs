using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgGoodsLibrary
{
	public int Id { get; private set; }

	public int Group { get; private set; }

	public IReadOnlyList<int> LevelInterval { get; private set; }

	public int RandomRules { get; private set; }

	public IReadOnlyList<int> Weight { get; private set; }

	public IReadOnlyList<int> SellGoods { get; private set; }

	private CfgGoodsLibrary(ByteBuf _buf, _TbCommonGoodsLibrary _commonData)
	{
		Id = _buf.ReadInt();
		Group = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		LevelInterval = _commonData._field0.get_Item(index);
		RandomRules = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		Weight = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		SellGoods = _commonData._field2.get_Item(index3);
	}

	internal static CfgGoodsLibrary DeserializeCfgGoodsLibrary(ByteBuf _buf, _TbCommonGoodsLibrary _commonData)
	{
		return new CfgGoodsLibrary(_buf, _commonData);
	}
}
