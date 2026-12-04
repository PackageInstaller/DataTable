using Luban.Serialization;

namespace cfg.common;

public sealed class LiftInstance : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly int AoeID;

	public const int __ID__ = 172980227;

	public LiftInstance(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Desc = _buf.ReadString();
		AoeID = _buf.ReadInt();
	}

	public static LiftInstance DeserializeLiftInstance(ByteBuf _buf)
	{
		return new LiftInstance(_buf);
	}

	public override int GetTypeId()
	{
		return 172980227;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",aoeID:" + AoeID + ",}";
	}
}
