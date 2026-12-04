using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgRankRewards
{
	private string _RankIcon_fullPath;

	public int Id { get; private set; }

	public int RankId { get; private set; }

	public int RankType { get; private set; }

	public int RankLowerLimit { get; private set; }

	public int RankUpperLimit { get; private set; }

	public int Mail { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	public string RankIcon { get; private set; }

	public string RankIcon_fullPath => _RankIcon_fullPath ?? (_RankIcon_fullPath = "Res/05_Images/Sprite/UIWorldBossMain/" + RankIcon + ".png");

	private CfgRankRewards(ByteBuf _buf, _TbCommonRankRewards _commonData)
	{
		Id = _buf.ReadInt();
		RankId = _buf.ReadInt();
		RankType = _buf.ReadInt();
		RankLowerLimit = _buf.ReadInt();
		RankUpperLimit = _buf.ReadInt();
		Mail = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Reward = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		RankIcon = _commonData._field1.get_Item(index2);
	}

	internal static CfgRankRewards DeserializeCfgRankRewards(ByteBuf _buf, _TbCommonRankRewards _commonData)
	{
		return new CfgRankRewards(_buf, _commonData);
	}
}
