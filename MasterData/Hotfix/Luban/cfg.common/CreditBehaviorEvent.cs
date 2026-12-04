using Luban.Serialization;

namespace cfg.common;

public sealed class CreditBehaviorEvent : BeanBase
{
	public readonly int Id;

	public readonly string EventId;

	public readonly int DescId;

	public readonly int Delta;

	public readonly int DailyLimit;

	public const int __ID__ = 91924556;

	public CreditBehaviorEvent(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		EventId = _buf.ReadString();
		DescId = _buf.ReadInt();
		Delta = _buf.ReadInt();
		DailyLimit = _buf.ReadInt();
	}

	public static CreditBehaviorEvent DeserializeCreditBehaviorEvent(ByteBuf _buf)
	{
		return new CreditBehaviorEvent(_buf);
	}

	public override int GetTypeId()
	{
		return 91924556;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ Id:" + Id + ",EventId:" + EventId + ",DescId:" + DescId + ",Delta:" + Delta + ",DailyLimit:" + DailyLimit + ",}";
	}
}
