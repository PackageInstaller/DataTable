using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPetEggChallenge
{
	private string _Icon_fullPath;

	private string _BG_fullPath;

	private string _DiscIcon_fullPath;

	private string _BigBg_fullPath;

	public int Id { get; private set; }

	public int Sorting { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public string Icon { get; private set; }

	public string BigBg { get; private set; }

	public string BG { get; private set; }

	public string DiscIcon { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/" + Icon);

	public string BG_fullPath => _BG_fullPath ?? (_BG_fullPath = "Res/05_Images/Texture/UIChallenge/" + BG);

	public string DiscIcon_fullPath => _DiscIcon_fullPath ?? (_DiscIcon_fullPath = "Res/05_Images/Texture/UIChallenge/" + DiscIcon);

	public string BigBg_fullPath => _BigBg_fullPath ?? (_BigBg_fullPath = "Res/05_Images/Texture/UIBackground/UITrial/" + BigBg);

	private CfgPetEggChallenge(ByteBuf _buf, _TbCommonPetEggChallenge _commonData)
	{
		Id = _buf.ReadInt();
		Sorting = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		BigBg = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		BG = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		DiscIcon = _commonData._field3.get_Item(index4);
	}

	internal static CfgPetEggChallenge DeserializeCfgPetEggChallenge(ByteBuf _buf, _TbCommonPetEggChallenge _commonData)
	{
		return new CfgPetEggChallenge(_buf, _commonData);
	}
}
