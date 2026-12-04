using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSkinAccessory
{
	private string _JewelryIcon_fullPath;

	private string _EntityAsset_fullPath;

	public int Id { get; private set; }

	public string JewelryName { get; private set; }

	public string JewelryIcon { get; private set; }

	public int BodyParts { get; private set; }

	public string EntityAsset { get; private set; }

	public bool IsLock { get; private set; }

	public bool IsLockShow { get; private set; }

	public int Order { get; private set; }

	public string JewelryIcon_fullPath => _JewelryIcon_fullPath ?? (_JewelryIcon_fullPath = "Res/05_Images/Sprite/Icon_Equip/" + JewelryIcon + ".png");

	public string EntityAsset_fullPath => _EntityAsset_fullPath ?? (_EntityAsset_fullPath = "Res/03_Prefabs/Accessory/" + EntityAsset + ".prefab");

	private CfgSkinAccessory(ByteBuf _buf, _TbCommonSkinAccessory _commonData)
	{
		Id = _buf.ReadInt();
		JewelryName = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		JewelryIcon = _commonData._field0.get_Item(index);
		BodyParts = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		EntityAsset = _commonData._field1.get_Item(index2);
		IsLock = _buf.ReadBool();
		IsLockShow = _buf.ReadBool();
		Order = _buf.ReadInt();
	}

	internal static CfgSkinAccessory DeserializeCfgSkinAccessory(ByteBuf _buf, _TbCommonSkinAccessory _commonData)
	{
		return new CfgSkinAccessory(_buf, _commonData);
	}
}
