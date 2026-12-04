using Luban.Serialization;

namespace cfg.common;

public sealed class RankRule : BeanBase
{
	public readonly int Id;

	public readonly int RankName;

	public readonly int RatingName;

	public readonly int DisplayType;

	public readonly int RankGroupName;

	public readonly int SystemId;

	public readonly int ScoreSort;

	public readonly int ScoreType;

	public readonly int Filters;

	public readonly int TableIcon;

	public readonly int RequestLimit;

	public readonly int IsShow;

	public readonly int MyRank;

	public readonly int Order;

	public const int __ID__ = -1047362037;

	public RankRule(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		RankName = _buf.ReadInt();
		RatingName = _buf.ReadInt();
		DisplayType = _buf.ReadInt();
		RankGroupName = _buf.ReadInt();
		SystemId = _buf.ReadInt();
		ScoreSort = _buf.ReadInt();
		ScoreType = _buf.ReadInt();
		Filters = _buf.ReadInt();
		TableIcon = _buf.ReadInt();
		RequestLimit = _buf.ReadInt();
		IsShow = _buf.ReadInt();
		MyRank = _buf.ReadInt();
		Order = _buf.ReadInt();
	}

	public static RankRule DeserializeRankRule(ByteBuf _buf)
	{
		return new RankRule(_buf);
	}

	public override int GetTypeId()
	{
		return -1047362037;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",RankName:" + RankName + ",RatingName:" + RatingName + ",DisplayType:" + DisplayType + ",RankGroupName:" + RankGroupName + ",SystemId:" + SystemId + ",ScoreSort:" + ScoreSort + ",ScoreType:" + ScoreType + ",Filters:" + Filters + ",TableIcon:" + TableIcon + ",RequestLimit:" + RequestLimit + ",IsShow:" + IsShow + ",myRank:" + MyRank + ",order:" + Order + ",}";
	}
}
