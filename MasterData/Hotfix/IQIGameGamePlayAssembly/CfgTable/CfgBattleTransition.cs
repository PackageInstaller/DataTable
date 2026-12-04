using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgBattleTransition
{
	public int Id { get; private set; }

	public int BattleConditionID { get; private set; }

	public IReadOnlyList<int> Story2D { get; private set; }

	public int NextMonsterTeam { get; private set; }

	public int MonsterID { get; private set; }

	public string TimelineID { get; private set; }

	public bool ReBornPoint { get; private set; }

	private CfgBattleTransition(ByteBuf _buf, _TbCommonBattleTransition _commonData)
	{
		Id = _buf.ReadInt();
		BattleConditionID = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Story2D = _commonData._field0.get_Item(index);
		NextMonsterTeam = _buf.ReadInt();
		MonsterID = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		TimelineID = _commonData._field1.get_Item(index2);
		ReBornPoint = _buf.ReadBool();
	}

	internal static CfgBattleTransition DeserializeCfgBattleTransition(ByteBuf _buf, _TbCommonBattleTransition _commonData)
	{
		return new CfgBattleTransition(_buf, _commonData);
	}
}
