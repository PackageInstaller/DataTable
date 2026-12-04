using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSoulPlotGroup
{
	private string _Icon_fullPath;

	private string _SoulBgImage_fullPath;

	private string _SoulCgImage_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public int SoulId { get; private set; }

	public int HeroId { get; private set; }

	public int ItemId { get; private set; }

	public int PreGroup { get; private set; }

	public string Icon { get; private set; }

	public string UnlockDesc { get; private set; }

	public bool IsHide { get; private set; }

	public string SoulBgImage { get; private set; }

	public string SoulCgImage { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Texture/Translucent/UIGirlNewMemory/BookCover/" + Icon);

	public string SoulBgImage_fullPath => _SoulBgImage_fullPath ?? (_SoulBgImage_fullPath = "Res/05_Images/Texture/Translucent/NewStory/" + SoulBgImage);

	public string SoulCgImage_fullPath => _SoulCgImage_fullPath ?? (_SoulCgImage_fullPath = "Res/05_Images/Texture/Translucent/NewStory/" + SoulCgImage);

	private CfgSoulPlotGroup(ByteBuf _buf, _TbCommonSoulPlotGroup _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		SoulId = _buf.ReadInt();
		HeroId = _buf.ReadInt();
		ItemId = _buf.ReadInt();
		PreGroup = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		UnlockDesc = TableCenter.GetI18NText(_buf.ReadInt());
		IsHide = _buf.ReadBool();
		int index2 = _buf.ReadInt() - 1;
		SoulBgImage = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		SoulCgImage = _commonData._field2.get_Item(index3);
	}

	internal static CfgSoulPlotGroup DeserializeCfgSoulPlotGroup(ByteBuf _buf, _TbCommonSoulPlotGroup _commonData)
	{
		return new CfgSoulPlotGroup(_buf, _commonData);
	}
}
