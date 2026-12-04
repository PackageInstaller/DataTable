using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgMonsterTeamGroup
{
	public int Id { get; private set; }

	public IReadOnlyList<int> BattleScene { get; private set; }

	public IReadOnlyList<int> MonsterTeamID { get; private set; }

	public int MonsterTeamPower { get; private set; }

	public int DropID { get; private set; }

	public int BattleRound { get; private set; }

	public int BattleSuccID { get; private set; }

	public int Tag { get; private set; }

	public int Type { get; private set; }

	private CfgMonsterTeamGroup(ByteBuf _buf, _TbCommonMonsterTeamGroup _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		BattleScene = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		MonsterTeamID = _commonData._field1.get_Item(index2);
		MonsterTeamPower = _buf.ReadInt();
		DropID = _buf.ReadInt();
		BattleRound = _buf.ReadInt();
		BattleSuccID = _buf.ReadInt();
		Tag = _buf.ReadInt();
		Type = _buf.ReadInt();
	}

	internal static CfgMonsterTeamGroup DeserializeCfgMonsterTeamGroup(ByteBuf _buf, _TbCommonMonsterTeamGroup _commonData)
	{
		return new CfgMonsterTeamGroup(_buf, _commonData);
	}
}
