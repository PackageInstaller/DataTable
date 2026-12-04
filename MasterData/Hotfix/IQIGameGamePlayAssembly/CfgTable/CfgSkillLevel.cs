using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSkillLevel
{
	public int Id { get; private set; }

	public int SkillID { get; private set; }

	public int SkillLevel { get; private set; }

	public int UpNeedHeroLv { get; private set; }

	public IReadOnlyList<int> Cost { get; private set; }

	public IReadOnlyList<int> GoldCost { get; private set; }

	public bool IsShow { get; private set; }

	public IReadOnlyList<int> SkillVar { get; private set; }

	public string SkillStrengthen { get; private set; }

	public string EffectText { get; private set; }

	private CfgSkillLevel(ByteBuf _buf, _TbCommonSkillLevel _commonData)
	{
		Id = _buf.ReadInt();
		SkillID = _buf.ReadInt();
		SkillLevel = _buf.ReadInt();
		UpNeedHeroLv = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Cost = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		GoldCost = _commonData._field1.get_Item(index2);
		IsShow = _buf.ReadBool();
		int index3 = _buf.ReadInt() - 1;
		SkillVar = _commonData._field2.get_Item(index3);
		SkillStrengthen = TableCenter.GetI18NText(_buf.ReadInt());
		EffectText = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgSkillLevel DeserializeCfgSkillLevel(ByteBuf _buf, _TbCommonSkillLevel _commonData)
	{
		return new CfgSkillLevel(_buf, _commonData);
	}
}
