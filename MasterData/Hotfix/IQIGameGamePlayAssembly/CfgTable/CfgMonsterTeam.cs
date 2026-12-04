using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgMonsterTeam
{
	public int Id { get; private set; }

	public int BattleTransition { get; private set; }

	public IReadOnlyList<int> MonsterId { get; private set; }

	public IReadOnlyList<int> MonsterLv { get; private set; }

	public IReadOnlyList<int> BornPoint { get; private set; }

	public IReadOnlyList<int> MonsterPower { get; private set; }

	public IReadOnlyList<int> MonsterPowerType { get; private set; }

	public IReadOnlyList<IReadOnlyList<int>> MonsterAttrCorr { get; private set; }

	private CfgMonsterTeam(ByteBuf _buf, _TbCommonMonsterTeam _commonData)
	{
		Id = _buf.ReadInt();
		BattleTransition = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		MonsterId = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		MonsterLv = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		BornPoint = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		MonsterPower = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		MonsterPowerType = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		MonsterAttrCorr = _commonData._field5.get_Item(index6);
	}

	internal static CfgMonsterTeam DeserializeCfgMonsterTeam(ByteBuf _buf, _TbCommonMonsterTeam _commonData)
	{
		return new CfgMonsterTeam(_buf, _commonData);
	}
}
