using Luban.Serialization;

namespace cfg.common;

public sealed class LoadTipRes : BeanBase
{
	public readonly int Id;

	public readonly int SubjectId;

	public readonly int TipSort;

	public readonly bool TipDisable;

	public readonly int TipTitle;

	public readonly int TipDetail;

	public const int __ID__ = 1393943182;

	public LoadTipRes(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		SubjectId = _buf.ReadInt();
		TipSort = _buf.ReadInt();
		TipDisable = _buf.ReadBool();
		TipTitle = _buf.ReadInt();
		TipDetail = _buf.ReadInt();
	}

	public static LoadTipRes DeserializeLoadTipRes(ByteBuf _buf)
	{
		return new LoadTipRes(_buf);
	}

	public override int GetTypeId()
	{
		return 1393943182;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",SubjectId:" + SubjectId + ",TipSort:" + TipSort + ",TipDisable:" + TipDisable + ",TipTitle:" + TipTitle + ",TipDetail:" + TipDetail + ",}";
	}
}
