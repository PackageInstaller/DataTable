using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgOptionalGiftPack
{
	public int Id { get; private set; }

	public int ChoicesNum { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	public IReadOnlyList<int> Num { get; private set; }

	private CfgOptionalGiftPack(ByteBuf _buf, _TbCommonOptionalGiftPack _commonData)
	{
		Id = _buf.ReadInt();
		ChoicesNum = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Reward = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Num = _commonData._field1.get_Item(index2);
	}

	internal static CfgOptionalGiftPack DeserializeCfgOptionalGiftPack(ByteBuf _buf, _TbCommonOptionalGiftPack _commonData)
	{
		return new CfgOptionalGiftPack(_buf, _commonData);
	}
}
