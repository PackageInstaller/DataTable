using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSoul
{
	private string _SoulMemoryPicture_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public int Type { get; private set; }

	public bool IsHide { get; private set; }

	public int DefaultSkin { get; private set; }

	public IReadOnlyList<int> HeroIds { get; private set; }

	public int DefaultHero { get; private set; }

	public string BirthDay { get; private set; }

	public int BirthDayMail { get; private set; }

	public float HeroHeight { get; private set; }

	public float HeroWeight { get; private set; }

	public string HeroConstellation { get; private set; }

	public string CVName { get; private set; }

	public string SoulMemoryPicture { get; private set; }

	public bool IsSoulMemoryOpen { get; private set; }

	public string SoulLovedThing { get; private set; }

	public int FavorabilityItem { get; private set; }

	public string SoulMemoryPicture_fullPath => _SoulMemoryPicture_fullPath ?? (_SoulMemoryPicture_fullPath = "Res/03_Prefabs/Memory/BookWrapper/" + SoulMemoryPicture + ".prefab");

	private CfgSoul(ByteBuf _buf, _TbCommonSoul _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Type = _buf.ReadInt();
		IsHide = _buf.ReadBool();
		DefaultSkin = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		HeroIds = _commonData._field0.get_Item(index);
		DefaultHero = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		BirthDay = _commonData._field1.get_Item(index2);
		BirthDayMail = _buf.ReadInt();
		HeroHeight = _buf.ReadFloat();
		HeroWeight = _buf.ReadFloat();
		HeroConstellation = TableCenter.GetI18NText(_buf.ReadInt());
		CVName = TableCenter.GetI18NText(_buf.ReadInt());
		int index3 = _buf.ReadInt() - 1;
		SoulMemoryPicture = _commonData._field2.get_Item(index3);
		IsSoulMemoryOpen = _buf.ReadBool();
		int index4 = _buf.ReadInt() - 1;
		SoulLovedThing = _commonData._field3.get_Item(index4);
		FavorabilityItem = _buf.ReadInt();
	}

	internal static CfgSoul DeserializeCfgSoul(ByteBuf _buf, _TbCommonSoul _commonData)
	{
		return new CfgSoul(_buf, _commonData);
	}
}
