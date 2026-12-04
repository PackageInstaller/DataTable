using Luban.Serialization;

namespace cfg.common;

public sealed class ResultRank : BeanBase
{
	public readonly int Id;

	public readonly int MatchSCID;

	public readonly int Ranking;

	public const int __ID__ = 1019425260;

	public ResultRank(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		MatchSCID = _buf.ReadInt();
		Ranking = _buf.ReadInt();
	}

	public static ResultRank DeserializeResultRank(ByteBuf _buf)
	{
		return new ResultRank(_buf);
	}

	public override int GetTypeId()
	{
		return 1019425260;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",MatchSCID:" + MatchSCID + ",Ranking:" + Ranking + ",}";
	}
}
