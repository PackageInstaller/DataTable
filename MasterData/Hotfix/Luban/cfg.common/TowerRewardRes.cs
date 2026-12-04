using Luban.Serialization;

namespace cfg.common;

public sealed class TowerRewardRes : BeanBase
{
	public readonly int Id;

	public readonly int GName;

	public readonly string GResource;

	public const int __ID__ = -57063317;

	public TowerRewardRes(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		GName = _buf.ReadInt();
		GResource = _buf.ReadString();
	}

	public static TowerRewardRes DeserializeTowerRewardRes(ByteBuf _buf)
	{
		return new TowerRewardRes(_buf);
	}

	public override int GetTypeId()
	{
		return -57063317;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",GName:" + GName + ",GResource:" + GResource + ",}";
	}
}
