using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgGlobalBuff
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Icon { get; private set; }

	public int BuffTime { get; private set; }

	public int Group { get; private set; }

	public int EffectType { get; private set; }

	public IReadOnlyList<string> EffectParams { get; private set; }

	private CfgGlobalBuff(ByteBuf _buf, _TbCommonGlobalBuff _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		BuffTime = _buf.ReadInt();
		Group = _buf.ReadInt();
		EffectType = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		EffectParams = _commonData._field1.get_Item(index2);
	}

	internal static CfgGlobalBuff DeserializeCfgGlobalBuff(ByteBuf _buf, _TbCommonGlobalBuff _commonData)
	{
		return new CfgGlobalBuff(_buf, _commonData);
	}
}
