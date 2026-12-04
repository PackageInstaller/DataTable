using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgItem
{
	private string _Icon_fullPath;

	private string _MoneyIcon_fullPath;

	private string _EquipCard_fullPath;

	private string _IconBig_fullPath;

	private string _EquipShow_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Describe { get; private set; }

	public ItemType Type { get; private set; }

	public string TypeDesc { get; private set; }

	public int SubType { get; private set; }

	public bool LevelOnly { get; private set; }

	public int Quality { get; private set; }

	public int Tab { get; private set; }

	public IReadOnlyList<int> Tags { get; private set; }

	public int Sort { get; private set; }

	public int DropMaxNum { get; private set; }

	public int SellID { get; private set; }

	public int SellPrice { get; private set; }

	public string Icon { get; private set; }

	public string IconBig { get; private set; }

	public string EffectTxt { get; private set; }

	public bool IsVisible { get; private set; }

	public bool KeyItemDisplay { get; private set; }

	public int MaxNum { get; private set; }

	public string MoneyIcon { get; private set; }

	public string StartTime { get; private set; }

	public string ExpirationTime { get; private set; }

	public int BatchUseLimit { get; private set; }

	public IReadOnlyList<int> UseArea { get; private set; }

	public int Durability { get; private set; }

	public bool RetentionAfterUse { get; private set; }

	public int UseConditionID { get; private set; }

	public int ItemEffectID { get; private set; }

	public int GameArea { get; private set; }

	public IReadOnlyList<int> JumpId { get; private set; }

	public IReadOnlyList<HeroClassType> WearableHeroClass { get; private set; }

	public int InitialLevel { get; private set; }

	public int InitialStar { get; private set; }

	public int StarLimit { get; private set; }

	public IReadOnlyList<IReadOnlyList<int>> PabilityID { get; private set; }

	public string EquipCard { get; private set; }

	public string EquipShow { get; private set; }

	public IReadOnlyList<int> DecomposeReward { get; private set; }

	public IReadOnlyList<int> AttTypes { get; private set; }

	public IReadOnlyList<int> AttValues { get; private set; }

	public int ColdDownTimer { get; private set; }

	public IReadOnlyList<int> AddService { get; private set; }

	public IReadOnlyList<int> RemoveService { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/" + Icon);

	public string MoneyIcon_fullPath => _MoneyIcon_fullPath ?? (_MoneyIcon_fullPath = "Res/05_Images/Sprite/" + MoneyIcon);

	public string EquipCard_fullPath => _EquipCard_fullPath ?? (_EquipCard_fullPath = "Res/05_Images/Texture/UIEquipRes/UIEquipBodyImage/" + EquipCard);

	public string IconBig_fullPath => _IconBig_fullPath ?? (_IconBig_fullPath = "Res/05_Images/Sprite/" + IconBig);

	public string EquipShow_fullPath => _EquipShow_fullPath ?? (_EquipShow_fullPath = "Res/05_Images/Sprite/UIEquipHalfBody/UIEquipHalfBodyImage/" + EquipShow);

	private CfgItem(ByteBuf _buf, _TbCommonItem _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Describe = TableCenter.GetI18NText(_buf.ReadInt());
		Type = (ItemType)_buf.ReadInt();
		TypeDesc = TableCenter.GetI18NText(_buf.ReadInt());
		SubType = _buf.ReadInt();
		LevelOnly = _buf.ReadBool();
		Quality = _buf.ReadInt();
		Tab = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Tags = _commonData._field0.get_Item(index);
		Sort = _buf.ReadInt();
		DropMaxNum = _buf.ReadInt();
		SellID = _buf.ReadInt();
		SellPrice = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		Icon = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		IconBig = _commonData._field2.get_Item(index3);
		EffectTxt = TableCenter.GetI18NText(_buf.ReadInt());
		IsVisible = _buf.ReadBool();
		KeyItemDisplay = _buf.ReadBool();
		MaxNum = _buf.ReadInt();
		int index4 = _buf.ReadInt() - 1;
		MoneyIcon = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		StartTime = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		ExpirationTime = _commonData._field5.get_Item(index6);
		BatchUseLimit = _buf.ReadInt();
		int index7 = _buf.ReadInt() - 1;
		UseArea = _commonData._field6.get_Item(index7);
		Durability = _buf.ReadInt();
		RetentionAfterUse = _buf.ReadBool();
		UseConditionID = _buf.ReadInt();
		ItemEffectID = _buf.ReadInt();
		GameArea = _buf.ReadInt();
		int index8 = _buf.ReadInt() - 1;
		JumpId = _commonData._field7.get_Item(index8);
		int index9 = _buf.ReadInt() - 1;
		WearableHeroClass = _commonData._field8.get_Item(index9);
		InitialLevel = _buf.ReadInt();
		InitialStar = _buf.ReadInt();
		StarLimit = _buf.ReadInt();
		int index10 = _buf.ReadInt() - 1;
		PabilityID = _commonData._field9.get_Item(index10);
		int index11 = _buf.ReadInt() - 1;
		EquipCard = _commonData._field10.get_Item(index11);
		int index12 = _buf.ReadInt() - 1;
		EquipShow = _commonData._field11.get_Item(index12);
		int index13 = _buf.ReadInt() - 1;
		DecomposeReward = _commonData._field12.get_Item(index13);
		int index14 = _buf.ReadInt() - 1;
		AttTypes = _commonData._field13.get_Item(index14);
		int index15 = _buf.ReadInt() - 1;
		AttValues = _commonData._field14.get_Item(index15);
		ColdDownTimer = _buf.ReadInt();
		int index16 = _buf.ReadInt() - 1;
		AddService = _commonData._field15.get_Item(index16);
		int index17 = _buf.ReadInt() - 1;
		RemoveService = _commonData._field16.get_Item(index17);
	}

	internal static CfgItem DeserializeCfgItem(ByteBuf _buf, _TbCommonItem _commonData)
	{
		return new CfgItem(_buf, _commonData);
	}
}
