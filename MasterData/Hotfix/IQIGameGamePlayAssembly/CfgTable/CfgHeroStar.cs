using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgHeroStar
{
	public int Id { get; private set; }

	public int HeroId { get; private set; }

	public int BigStar { get; private set; }

	public int Star { get; private set; }

	public IReadOnlyList<int> Cost { get; private set; }

	public IReadOnlyList<int> GoldCost { get; private set; }

	public IReadOnlyList<int> AttTypes { get; private set; }

	public IReadOnlyList<int> AttValues { get; private set; }

	public IReadOnlyList<float> DeltaAttrValues { get; private set; }

	public IReadOnlyList<int> SkillIdMap { get; private set; }

	public string SkillName { get; private set; }

	public string SkillEffectText { get; private set; }

	public bool IsShowFeature { get; private set; }

	public string ShowFeatureText { get; private set; }

	private CfgHeroStar(ByteBuf _buf, _TbCommonHeroStar _commonData)
	{
		Id = _buf.ReadInt();
		HeroId = _buf.ReadInt();
		BigStar = _buf.ReadInt();
		Star = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Cost = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		GoldCost = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		AttTypes = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		AttValues = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		DeltaAttrValues = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		SkillIdMap = _commonData._field5.get_Item(index6);
		SkillName = TableCenter.GetI18NText(_buf.ReadInt());
		SkillEffectText = TableCenter.GetI18NText(_buf.ReadInt());
		IsShowFeature = _buf.ReadBool();
		ShowFeatureText = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgHeroStar DeserializeCfgHeroStar(ByteBuf _buf, _TbCommonHeroStar _commonData)
	{
		return new CfgHeroStar(_buf, _commonData);
	}
}
