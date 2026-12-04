using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgBattleCondition
{
	public int Id { get; private set; }

	public int Type { get; private set; }

	public IReadOnlyList<int> Param { get; private set; }

	private CfgBattleCondition(ByteBuf _buf, _TbCommonBattleCondition _commonData)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Param = _commonData._field0.get_Item(index);
	}

	internal static CfgBattleCondition DeserializeCfgBattleCondition(ByteBuf _buf, _TbCommonBattleCondition _commonData)
	{
		return new CfgBattleCondition(_buf, _commonData);
	}
}
