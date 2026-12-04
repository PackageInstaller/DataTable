using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgLocalBattle
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public IReadOnlyList<int> MonsterTeams { get; private set; }

	public int StrikeTeam { get; private set; }

	public int BattleSuccID { get; private set; }

	public int BattleScene { get; private set; }

	public IReadOnlyList<int> Hero { get; private set; }

	public IReadOnlyList<int> Pet { get; private set; }

	public IReadOnlyList<int> Lv { get; private set; }

	private CfgLocalBattle(ByteBuf _buf, _TbCommonLocalBattle _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		MonsterTeams = _commonData._field0.get_Item(index);
		StrikeTeam = _buf.ReadInt();
		BattleSuccID = _buf.ReadInt();
		BattleScene = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		Hero = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		Pet = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		Lv = _commonData._field3.get_Item(index4);
	}

	internal static CfgLocalBattle DeserializeCfgLocalBattle(ByteBuf _buf, _TbCommonLocalBattle _commonData)
	{
		return new CfgLocalBattle(_buf, _commonData);
	}
}
