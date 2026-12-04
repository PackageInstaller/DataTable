using Luban.Serialization;

namespace cfg.common;

public sealed class CreditBehaviorLimit : BeanBase
{
	public readonly int Id;

	public readonly string EventId;

	public readonly int Describe;

	public readonly int LimitTime;

	public readonly int Tips;

	public readonly int IsGM;

	public const int __ID__ = 98009453;

	public CreditBehaviorLimit(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		EventId = _buf.ReadString();
		Describe = _buf.ReadInt();
		LimitTime = _buf.ReadInt();
		Tips = _buf.ReadInt();
		IsGM = _buf.ReadInt();
	}

	public static CreditBehaviorLimit DeserializeCreditBehaviorLimit(ByteBuf _buf)
	{
		return new CreditBehaviorLimit(_buf);
	}

	public override int GetTypeId()
	{
		return 98009453;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ Id:" + Id + ",EventId:" + EventId + ",Describe:" + Describe + ",LimitTime:" + LimitTime + ",Tips:" + Tips + ",IsGM:" + IsGM + ",}";
	}
}
