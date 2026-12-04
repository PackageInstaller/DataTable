using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgRegionInstance
{
	private string _MapPath_fullPath;

	private string _Icon_fullPath;

	public int Id { get; private set; }

	public bool IsHide { get; private set; }

	public int Category { get; private set; }

	public int ShowCondition { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public string LoadingBackGround { get; private set; }

	public string GameplayConfig { get; private set; }

	public int Version { get; private set; }

	public int SceneId { get; private set; }

	public string ServiceCfgDir { get; private set; }

	public int GameArea { get; private set; }

	public string MapPath { get; private set; }

	public IReadOnlyList<string> CenterPoint { get; private set; }

	public IReadOnlyList<int> EntityCollectItem { get; private set; }

	public IReadOnlyList<int> EntityCollectItemNum { get; private set; }

	public string Icon { get; private set; }

	public string MapPath_fullPath => _MapPath_fullPath ?? (_MapPath_fullPath = "Res/03_Prefabs/UI/Map/" + MapPath + ".prefab");

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/" + Icon);

	private CfgRegionInstance(ByteBuf _buf, _TbCommonRegionInstance _commonData)
	{
		Id = _buf.ReadInt();
		IsHide = _buf.ReadBool();
		Category = _buf.ReadInt();
		ShowCondition = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		LoadingBackGround = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		GameplayConfig = _commonData._field1.get_Item(index2);
		Version = _buf.ReadInt();
		SceneId = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		ServiceCfgDir = _commonData._field2.get_Item(index3);
		GameArea = _buf.ReadInt();
		int index4 = _buf.ReadInt() - 1;
		MapPath = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		CenterPoint = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		EntityCollectItem = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		EntityCollectItemNum = _commonData._field6.get_Item(index7);
		int index8 = _buf.ReadInt() - 1;
		Icon = _commonData._field7.get_Item(index8);
	}

	internal static CfgRegionInstance DeserializeCfgRegionInstance(ByteBuf _buf, _TbCommonRegionInstance _commonData)
	{
		return new CfgRegionInstance(_buf, _commonData);
	}
}
