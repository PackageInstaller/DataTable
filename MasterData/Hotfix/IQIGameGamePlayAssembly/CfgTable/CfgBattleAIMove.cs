using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgBattleAIMove
{
	public int Id { get; private set; }

	public int Type { get; private set; }

	public IReadOnlyList<int> Param { get; private set; }

	private CfgBattleAIMove(ByteBuf _buf, _TbCommonBattleAIMove _commonData)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Param = _commonData._field0.get_Item(index);
	}

	internal static CfgBattleAIMove DeserializeCfgBattleAIMove(ByteBuf _buf, _TbCommonBattleAIMove _commonData)
	{
		return new CfgBattleAIMove(_buf, _commonData);
	}
}
