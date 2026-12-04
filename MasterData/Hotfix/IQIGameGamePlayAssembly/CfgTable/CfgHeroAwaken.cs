using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgHeroAwaken
{
	public int Id { get; private set; }

	public int HeroId { get; private set; }

	public int AwakenLevel { get; private set; }

	public int MaxHeroLevel { get; private set; }

	public IReadOnlyList<int> Cost { get; private set; }

	public IReadOnlyList<int> GoldCost { get; private set; }

	public int UnlockHomelandSkillID { get; private set; }

	public int UnlockHeroSkin { get; private set; }

	public IReadOnlyList<int> AttType { get; private set; }

	public IReadOnlyList<int> AttValue { get; private set; }

	private CfgHeroAwaken(ByteBuf _buf, _TbCommonHeroAwaken _commonData)
	{
		Id = _buf.ReadInt();
		HeroId = _buf.ReadInt();
		AwakenLevel = _buf.ReadInt();
		MaxHeroLevel = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Cost = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		GoldCost = _commonData._field1.get_Item(index2);
		UnlockHomelandSkillID = _buf.ReadInt();
		UnlockHeroSkin = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		AttType = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		AttValue = _commonData._field3.get_Item(index4);
	}

	internal static CfgHeroAwaken DeserializeCfgHeroAwaken(ByteBuf _buf, _TbCommonHeroAwaken _commonData)
	{
		return new CfgHeroAwaken(_buf, _commonData);
	}
}
