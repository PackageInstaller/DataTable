using Luban.Serialization;

namespace cfg.common;

public sealed class TierRes : BeanBase
{
	public readonly int ID;

	public readonly int GroupID;

	public readonly int TierName;

	public readonly int TierIcon;

	public readonly int TierGName;

	public readonly int TierGIcon;

	public const int __ID__ = -808795589;

	public TierRes(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		GroupID = _buf.ReadInt();
		TierName = _buf.ReadInt();
		TierIcon = _buf.ReadInt();
		TierGName = _buf.ReadInt();
		TierGIcon = _buf.ReadInt();
	}

	public static TierRes DeserializeTierRes(ByteBuf _buf)
	{
		return new TierRes(_buf);
	}

	public override int GetTypeId()
	{
		return -808795589;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",GroupID:" + GroupID + ",TierName:" + TierName + ",TierIcon:" + TierIcon + ",TierGName:" + TierGName + ",TierGIcon:" + TierGIcon + ",}";
	}
}
