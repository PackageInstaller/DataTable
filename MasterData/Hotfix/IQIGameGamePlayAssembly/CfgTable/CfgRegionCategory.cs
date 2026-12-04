using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgRegionCategory
{
	private string _WorldIcon_fullPath;

	private string _Icon_fullPath;

	public int Id { get; private set; }

	public int WorldGroup { get; private set; }

	public string World { get; private set; }

	public string WorldIcon { get; private set; }

	public string WorldArea { get; private set; }

	public int Order { get; private set; }

	public string Icon { get; private set; }

	public string WorldIcon_fullPath => _WorldIcon_fullPath ?? (_WorldIcon_fullPath = "Res/05_Images/Sprite/UILevelMap/WorldMapIcon/" + WorldIcon);

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/UILevelMap/MapAreaIcon/" + Icon);

	private CfgRegionCategory(ByteBuf _buf, _TbCommonRegionCategory _commonData)
	{
		Id = _buf.ReadInt();
		WorldGroup = _buf.ReadInt();
		World = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		WorldIcon = _commonData._field0.get_Item(index);
		WorldArea = TableCenter.GetI18NText(_buf.ReadInt());
		Order = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		Icon = _commonData._field1.get_Item(index2);
	}

	internal static CfgRegionCategory DeserializeCfgRegionCategory(ByteBuf _buf, _TbCommonRegionCategory _commonData)
	{
		return new CfgRegionCategory(_buf, _commonData);
	}
}
