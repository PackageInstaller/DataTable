using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPet
{
	private string _Icon_fullPath;

	private string _PetHalfBodyImage_fullPath;

	private string _UIEntityAsset_fullPath;

	private string _PetBodyImage_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public PetType Type { get; private set; }

	public string TypeName { get; private set; }

	public int Sort { get; private set; }

	public string Icon { get; private set; }

	public string PetHalfBodyImage { get; private set; }

	public string PetBodyImage { get; private set; }

	public string BattleEntityAsset { get; private set; }

	public string UIEntityAsset { get; private set; }

	public int EntityID { get; private set; }

	public float IncubationScale { get; private set; }

	public IReadOnlyList<float> IncubationPosition { get; private set; }

	public float DepotScale { get; private set; }

	public IReadOnlyList<float> DepotPosition { get; private set; }

	public float EntityModelScale { get; private set; }

	public int InitialLevel { get; private set; }

	public int LevelLimit { get; private set; }

	public IReadOnlyList<IReadOnlyList<int>> RandomPabilityPoolId { get; private set; }

	public IReadOnlyList<int> ReSelectCost { get; private set; }

	public IReadOnlyList<int> ReleaseReward { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/Icon_MonsterHead/" + Icon);

	public string PetHalfBodyImage_fullPath => _PetHalfBodyImage_fullPath ?? (_PetHalfBodyImage_fullPath = "Res/05_Images/Texture/UIPetRes/UIPetHalfBody/" + PetHalfBodyImage);

	public string UIEntityAsset_fullPath => _UIEntityAsset_fullPath ?? (_UIEntityAsset_fullPath = "Res/03_Prefabs/Entity/" + UIEntityAsset + "/mu_" + UIEntityAsset + ".prefab");

	public string PetBodyImage_fullPath => _PetBodyImage_fullPath ?? (_PetBodyImage_fullPath = "Res/05_Images/Texture/Translucent/UIPetBody/" + PetBodyImage);

	private CfgPet(ByteBuf _buf, _TbCommonPet _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Type = (PetType)_buf.ReadInt();
		TypeName = TableCenter.GetI18NText(_buf.ReadInt());
		Sort = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		PetHalfBodyImage = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		PetBodyImage = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		BattleEntityAsset = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		UIEntityAsset = _commonData._field4.get_Item(index5);
		EntityID = _buf.ReadInt();
		IncubationScale = _buf.ReadFloat();
		int index6 = _buf.ReadInt() - 1;
		IncubationPosition = _commonData._field5.get_Item(index6);
		DepotScale = _buf.ReadFloat();
		int index7 = _buf.ReadInt() - 1;
		DepotPosition = _commonData._field6.get_Item(index7);
		EntityModelScale = _buf.ReadFloat();
		InitialLevel = _buf.ReadInt();
		LevelLimit = _buf.ReadInt();
		int index8 = _buf.ReadInt() - 1;
		RandomPabilityPoolId = _commonData._field7.get_Item(index8);
		int index9 = _buf.ReadInt() - 1;
		ReSelectCost = _commonData._field8.get_Item(index9);
		int index10 = _buf.ReadInt() - 1;
		ReleaseReward = _commonData._field9.get_Item(index10);
	}

	internal static CfgPet DeserializeCfgPet(ByteBuf _buf, _TbCommonPet _commonData)
	{
		return new CfgPet(_buf, _commonData);
	}
}
