using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgWorldBossEvent
{
	private string _BackGroundImage_fullPath;

	private string _MonsterShowPrefab_fullPath;

	public int Id { get; private set; }

	public int Order { get; private set; }

	public int Monster { get; private set; }

	public int MonsterTeamGroup { get; private set; }

	public string Icon { get; private set; }

	public string BackGroundImage { get; private set; }

	public string MonsterShowPrefab { get; private set; }

	public int RecommendPower { get; private set; }

	public float PowerGrowthUP { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	public int RankId { get; private set; }

	public int StartReduce { get; private set; }

	public string BackGroundImage_fullPath => _BackGroundImage_fullPath ?? (_BackGroundImage_fullPath = "Res/05_Images/Texture/Icon_WorldBoss/Frame_WorldBoss/" + BackGroundImage + ".png");

	public string MonsterShowPrefab_fullPath => _MonsterShowPrefab_fullPath ?? (_MonsterShowPrefab_fullPath = "Res/03_Prefabs/UI/WorldBoss/" + MonsterShowPrefab + ".prefab");

	private CfgWorldBossEvent(ByteBuf _buf, _TbCommonWorldBossEvent _commonData)
	{
		Id = _buf.ReadInt();
		Order = _buf.ReadInt();
		Monster = _buf.ReadInt();
		MonsterTeamGroup = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		BackGroundImage = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		MonsterShowPrefab = _commonData._field2.get_Item(index3);
		RecommendPower = _buf.ReadInt();
		PowerGrowthUP = _buf.ReadFloat();
		int index4 = _buf.ReadInt() - 1;
		Reward = _commonData._field3.get_Item(index4);
		RankId = _buf.ReadInt();
		StartReduce = _buf.ReadInt();
	}

	internal static CfgWorldBossEvent DeserializeCfgWorldBossEvent(ByteBuf _buf, _TbCommonWorldBossEvent _commonData)
	{
		return new CfgWorldBossEvent(_buf, _commonData);
	}
}
