using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgRank
{
	public int Id { get; private set; }

	public int RankingMaxLength { get; private set; }

	public int RankingShowLength { get; private set; }

	private CfgRank(ByteBuf _buf, _TbCommonRank _commonData)
	{
		Id = _buf.ReadInt();
		RankingMaxLength = _buf.ReadInt();
		RankingShowLength = _buf.ReadInt();
	}

	internal static CfgRank DeserializeCfgRank(ByteBuf _buf, _TbCommonRank _commonData)
	{
		return new CfgRank(_buf, _commonData);
	}
}
