using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSignIn
{
	private string _BackGround_fullPath;

	private string _BackGroundPrefab_fullPath;

	private string _HolidayPopBg_fullPath;

	public int Id { get; private set; }

	public string Date { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	public string BackGround { get; private set; }

	public string BackGroundPrefab { get; private set; }

	public bool IsRetroactive { get; private set; }

	public string HolidayName { get; private set; }

	public string HolidayPopBg { get; private set; }

	public string FestivalName { get; private set; }

	public IReadOnlyList<string> EventIcon { get; private set; }

	public IReadOnlyList<string> EventName { get; private set; }

	public string BackGround_fullPath => _BackGround_fullPath ?? (_BackGround_fullPath = "Res/05_Images/Sprite/UIActivitySign/" + BackGround);

	public string BackGroundPrefab_fullPath => _BackGroundPrefab_fullPath ?? (_BackGroundPrefab_fullPath = "Res/03_Prefabs/UI/_ActivitySign/" + BackGroundPrefab + ".prefab");

	public string HolidayPopBg_fullPath => _HolidayPopBg_fullPath ?? (_HolidayPopBg_fullPath = "Res/05_Images/Sprite/ActivitySign/" + HolidayPopBg + ".png");

	private CfgSignIn(ByteBuf _buf, _TbCommonSignIn _commonData)
	{
		Id = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Date = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Reward = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		BackGround = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		BackGroundPrefab = _commonData._field3.get_Item(index4);
		IsRetroactive = _buf.ReadBool();
		HolidayName = TableCenter.GetI18NText(_buf.ReadInt());
		int index5 = _buf.ReadInt() - 1;
		HolidayPopBg = _commonData._field4.get_Item(index5);
		FestivalName = TableCenter.GetI18NText(_buf.ReadInt());
		int index6 = _buf.ReadInt() - 1;
		EventIcon = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		EventName = _commonData._field6.get_Item(index7);
	}

	internal static CfgSignIn DeserializeCfgSignIn(ByteBuf _buf, _TbCommonSignIn _commonData)
	{
		return new CfgSignIn(_buf, _commonData);
	}
}
