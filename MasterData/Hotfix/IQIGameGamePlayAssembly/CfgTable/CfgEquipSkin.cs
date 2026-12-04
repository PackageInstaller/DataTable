using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgEquipSkin
{
	private string _Icon_fullPath;

	private string _Card_fullPath;

	private string _EquipShow_fullPath;

	private string _SkinShow_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Describe { get; private set; }

	public int ItemId { get; private set; }

	public string Icon { get; private set; }

	public string SkinShow { get; private set; }

	public string Card { get; private set; }

	public string EquipShow { get; private set; }

	public bool IsLockShow { get; private set; }

	public IReadOnlyList<int> AttTypes { get; private set; }

	public IReadOnlyList<int> AttValues { get; private set; }

	public IReadOnlyList<int> SkinSkill { get; private set; }

	public IReadOnlyList<string> Story { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/" + Icon);

	public string Card_fullPath => _Card_fullPath ?? (_Card_fullPath = "Res/05_Images/Texture/" + Card);

	public string EquipShow_fullPath => _EquipShow_fullPath ?? (_EquipShow_fullPath = "Res/05_Images/Sprite/" + EquipShow);

	public string SkinShow_fullPath => _SkinShow_fullPath ?? (_SkinShow_fullPath = "Res/05_Images/Sprite/" + SkinShow);

	private CfgEquipSkin(ByteBuf _buf, _TbCommonEquipSkin _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Describe = TableCenter.GetI18NText(_buf.ReadInt());
		ItemId = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		SkinShow = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		Card = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		EquipShow = _commonData._field3.get_Item(index4);
		IsLockShow = _buf.ReadBool();
		int index5 = _buf.ReadInt() - 1;
		AttTypes = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		AttValues = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		SkinSkill = _commonData._field6.get_Item(index7);
		int index8 = _buf.ReadInt() - 1;
		Story = _commonData._field7.get_Item(index8);
	}

	internal static CfgEquipSkin DeserializeCfgEquipSkin(ByteBuf _buf, _TbCommonEquipSkin _commonData)
	{
		return new CfgEquipSkin(_buf, _commonData);
	}
}
