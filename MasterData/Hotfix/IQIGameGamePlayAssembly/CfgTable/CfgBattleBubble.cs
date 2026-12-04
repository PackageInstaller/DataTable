using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgBattleBubble
{
	public int Id { get; private set; }

	public string Desc { get; private set; }

	public int Type { get; private set; }

	public int BattleConditionID { get; private set; }

	public int AudioID { get; private set; }

	public float DisplaySpeed { get; private set; }

	public IReadOnlyList<float> PositionOffset { get; private set; }

	private CfgBattleBubble(ByteBuf _buf, _TbCommonBattleBubble _commonData)
	{
		Id = _buf.ReadInt();
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		Type = _buf.ReadInt();
		BattleConditionID = _buf.ReadInt();
		AudioID = _buf.ReadInt();
		DisplaySpeed = _buf.ReadFloat();
		int index = _buf.ReadInt() - 1;
		PositionOffset = _commonData._field0.get_Item(index);
	}

	internal static CfgBattleBubble DeserializeCfgBattleBubble(ByteBuf _buf, _TbCommonBattleBubble _commonData)
	{
		return new CfgBattleBubble(_buf, _commonData);
	}
}
