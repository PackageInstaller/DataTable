using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgBuffEffect
{
	public int Id { get; private set; }

	public int Type { get; private set; }

	public IReadOnlyList<int> EffectParam { get; private set; }

	public IReadOnlyList<string> EffectStringParam { get; private set; }

	private CfgBuffEffect(ByteBuf _buf, _TbCommonBuffEffect _commonData)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		EffectParam = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		EffectStringParam = _commonData._field1.get_Item(index2);
	}

	internal static CfgBuffEffect DeserializeCfgBuffEffect(ByteBuf _buf, _TbCommonBuffEffect _commonData)
	{
		return new CfgBuffEffect(_buf, _commonData);
	}
}
