using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgHero
{
	private string _StarPrefab_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string EnglishName { get; private set; }

	public int HeroType { get; private set; }

	public int SoulId { get; private set; }

	public IReadOnlyList<int> TransItem { get; private set; }

	public int DefaultStar { get; private set; }

	public int DefaultSkin { get; private set; }

	public int Radius { get; private set; }

	public bool IsHide { get; private set; }

	public HeroClassType HeroClass { get; private set; }

	public IReadOnlyList<int> DefaultSkill { get; private set; }

	public HeroElementType HeroElementType { get; private set; }

	public IReadOnlyList<int> AttType { get; private set; }

	public IReadOnlyList<int> AttValue { get; private set; }

	public string AI { get; private set; }

	public string StarPrefab { get; private set; }

	public string StarPrefab_fullPath => _StarPrefab_fullPath ?? (_StarPrefab_fullPath = "Res/03_Prefabs/UI/HeroEvolutionPrefab/" + StarPrefab);

	private CfgHero(ByteBuf _buf, _TbCommonHero _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		EnglishName = TableCenter.GetI18NText(_buf.ReadInt());
		HeroType = _buf.ReadInt();
		SoulId = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		TransItem = _commonData._field0.get_Item(index);
		DefaultStar = _buf.ReadInt();
		DefaultSkin = _buf.ReadInt();
		Radius = _buf.ReadInt();
		IsHide = _buf.ReadBool();
		HeroClass = (HeroClassType)_buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		DefaultSkill = _commonData._field1.get_Item(index2);
		HeroElementType = (HeroElementType)_buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		AttType = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		AttValue = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		AI = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		StarPrefab = _commonData._field5.get_Item(index6);
	}

	internal static CfgHero DeserializeCfgHero(ByteBuf _buf, _TbCommonHero _commonData)
	{
		return new CfgHero(_buf, _commonData);
	}
}
