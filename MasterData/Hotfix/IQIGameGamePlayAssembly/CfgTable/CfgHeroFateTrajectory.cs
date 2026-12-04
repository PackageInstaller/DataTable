using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgHeroFateTrajectory
{
	public int Id { get; private set; }

	public int HeroId { get; private set; }

	public int GroupId { get; private set; }

	public int Stage { get; private set; }

	public string Name { get; private set; }

	public IReadOnlyList<int> Cost { get; private set; }

	public IReadOnlyList<int> GoldCost { get; private set; }

	public int NeedHeroLevel { get; private set; }

	public IReadOnlyList<int> AttType { get; private set; }

	public IReadOnlyList<int> AttValue { get; private set; }

	public int FavorLv { get; private set; }

	private CfgHeroFateTrajectory(ByteBuf _buf, _TbCommonHeroFateTrajectory _commonData)
	{
		Id = _buf.ReadInt();
		HeroId = _buf.ReadInt();
		GroupId = _buf.ReadInt();
		Stage = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Cost = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		GoldCost = _commonData._field1.get_Item(index2);
		NeedHeroLevel = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		AttType = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		AttValue = _commonData._field3.get_Item(index4);
		FavorLv = _buf.ReadInt();
	}

	internal static CfgHeroFateTrajectory DeserializeCfgHeroFateTrajectory(ByteBuf _buf, _TbCommonHeroFateTrajectory _commonData)
	{
		return new CfgHeroFateTrajectory(_buf, _commonData);
	}
}
