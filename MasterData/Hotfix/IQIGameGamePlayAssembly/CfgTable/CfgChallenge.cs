using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgChallenge
{
	private string _Icon_fullPath;

	private string _BG_fullPath;

	private string _DiscIcon_fullPath;

	private string _BigBg_fullPath;

	public int Id { get; private set; }

	public int Sorting { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public string RewardDesc { get; private set; }

	public string Icon { get; private set; }

	public string BigBg { get; private set; }

	public string BG { get; private set; }

	public string DiscIcon { get; private set; }

	public int Unlock { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/" + Icon);

	public string BG_fullPath => _BG_fullPath ?? (_BG_fullPath = "Res/05_Images/Texture/UIChallenge/" + BG);

	public string DiscIcon_fullPath => _DiscIcon_fullPath ?? (_DiscIcon_fullPath = "Res/05_Images/Texture/UIChallenge/" + DiscIcon);

	public string BigBg_fullPath => _BigBg_fullPath ?? (_BigBg_fullPath = "Res/05_Images/Texture/UIBackground/UITrial/" + BigBg);

	private CfgChallenge(ByteBuf _buf, _TbCommonChallenge _commonData)
	{
		Id = _buf.ReadInt();
		Sorting = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Name = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Desc = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		RewardDesc = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		Icon = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		BigBg = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		BG = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		DiscIcon = _commonData._field6.get_Item(index7);
		Unlock = _buf.ReadInt();
	}

	internal static CfgChallenge DeserializeCfgChallenge(ByteBuf _buf, _TbCommonChallenge _commonData)
	{
		return new CfgChallenge(_buf, _commonData);
	}
}
