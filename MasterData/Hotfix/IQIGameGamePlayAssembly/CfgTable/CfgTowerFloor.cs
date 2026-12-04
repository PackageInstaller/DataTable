using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgTowerFloor
{
	private string _Icon_fullPath;

	public int Id { get; private set; }

	public int Floor { get; private set; }

	public string Name { get; private set; }

	public int Tower { get; private set; }

	public IReadOnlyList<int> ClearReward { get; private set; }

	public int Unlock { get; private set; }

	public int Area { get; private set; }

	public int Position { get; private set; }

	public string Icon { get; private set; }

	public int MonsterTeamGroup { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/UITrial/Tower/" + Icon);

	private CfgTowerFloor(ByteBuf _buf, _TbCommonTowerFloor _commonData)
	{
		Id = _buf.ReadInt();
		Floor = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Tower = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		ClearReward = _commonData._field0.get_Item(index);
		Unlock = _buf.ReadInt();
		Area = _buf.ReadInt();
		Position = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		Icon = _commonData._field1.get_Item(index2);
		MonsterTeamGroup = _buf.ReadInt();
	}

	internal static CfgTowerFloor DeserializeCfgTowerFloor(ByteBuf _buf, _TbCommonTowerFloor _commonData)
	{
		return new CfgTowerFloor(_buf, _commonData);
	}
}
