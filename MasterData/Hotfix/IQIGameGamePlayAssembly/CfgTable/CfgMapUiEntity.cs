using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgMapUiEntity
{
	private string _Icon_fullPath;

	private string _SmallIcon_fullPath;

	private string _HeadIcon_fullPath;

	private string _Prefab_fullPath;

	public int Id { get; private set; }

	private string Remark { get; set; }

	public string Name { get; private set; }

	public string Describe { get; private set; }

	public string Icon { get; private set; }

	public string SmallIcon { get; private set; }

	public string HeadIcon { get; private set; }

	public string Prefab { get; private set; }

	public bool SyncWithEntityRotation { get; private set; }

	public bool StaticTerrainMimetic { get; private set; }

	public MapUiEntityType Type { get; private set; }

	public MapDisplayType MapDisplay { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/" + Icon);

	public string SmallIcon_fullPath => _SmallIcon_fullPath ?? (_SmallIcon_fullPath = "Res/05_Images/Sprite/" + SmallIcon);

	public string HeadIcon_fullPath => _HeadIcon_fullPath ?? (_HeadIcon_fullPath = "Res/05_Images/Sprite/Icon_LittleStoryHeroHead/" + HeadIcon + ".png");

	public string Prefab_fullPath => _Prefab_fullPath ?? (_Prefab_fullPath = "Res/03_Prefabs/UI/Map/" + Prefab + ".prefab");

	private CfgMapUiEntity(ByteBuf _buf, _TbCommonMapUiEntity _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Describe = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		SmallIcon = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		HeadIcon = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		Prefab = _commonData._field3.get_Item(index4);
		SyncWithEntityRotation = _buf.ReadBool();
		StaticTerrainMimetic = _buf.ReadBool();
		Type = (MapUiEntityType)_buf.ReadInt();
		MapDisplay = (MapDisplayType)_buf.ReadInt();
	}

	internal static CfgMapUiEntity DeserializeCfgMapUiEntity(ByteBuf _buf, _TbCommonMapUiEntity _commonData)
	{
		return new CfgMapUiEntity(_buf, _commonData);
	}
}
