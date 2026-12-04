using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgGuideBattle
{
	public int Id { get; private set; }

	public int CreateRoleStep { get; private set; }

	public int LocalBattleId { get; private set; }

	public IReadOnlyList<int> Function { get; private set; }

	public int NextStep { get; private set; }

	public int Type { get; private set; }

	public int HeroId { get; private set; }

	public int TriggerGuideId { get; private set; }

	public IReadOnlyList<float> Pos { get; private set; }

	public int SkillId { get; private set; }

	public int StoryId { get; private set; }

	public int UnitCid { get; private set; }

	public int UnitHp { get; private set; }

	private CfgGuideBattle(ByteBuf _buf, _TbCommonGuideBattle _commonData)
	{
		Id = _buf.ReadInt();
		CreateRoleStep = _buf.ReadInt();
		LocalBattleId = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Function = _commonData._field0.get_Item(index);
		NextStep = _buf.ReadInt();
		Type = _buf.ReadInt();
		HeroId = _buf.ReadInt();
		TriggerGuideId = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		Pos = _commonData._field1.get_Item(index2);
		SkillId = _buf.ReadInt();
		StoryId = _buf.ReadInt();
		UnitCid = _buf.ReadInt();
		UnitHp = _buf.ReadInt();
	}

	internal static CfgGuideBattle DeserializeCfgGuideBattle(ByteBuf _buf, _TbCommonGuideBattle _commonData)
	{
		return new CfgGuideBattle(_buf, _commonData);
	}
}
