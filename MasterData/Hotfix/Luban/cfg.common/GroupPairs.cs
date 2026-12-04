using Luban.Serialization;

namespace cfg.common;

public sealed class GroupPairs : BeanBase
{
	public readonly int GroupAreaID;

	public readonly int IDMS;

	public readonly int ExtendModeID;

	public const int __ID__ = -1435547235;

	public GroupPairs(ByteBuf _buf)
	{
		GroupAreaID = _buf.ReadInt();
		IDMS = _buf.ReadInt();
		ExtendModeID = _buf.ReadInt();
	}

	public static GroupPairs DeserializeGroupPairs(ByteBuf _buf)
	{
		return new GroupPairs(_buf);
	}

	public override int GetTypeId()
	{
		return -1435547235;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ GroupAreaID:" + GroupAreaID + ",IDMS:" + IDMS + ",ExtendModeID:" + ExtendModeID + ",}";
	}
}
