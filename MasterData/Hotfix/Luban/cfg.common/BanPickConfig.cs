using Luban.Serialization;

namespace cfg.common;

public sealed class BanPickConfig : BeanBase
{
	public readonly int Id;

	public readonly int DisplayTime;

	public readonly int PrepareTime;

	public readonly int LockTime;

	public readonly int BanTime;

	public readonly int AiPickRoleDelayTimeMin;

	public readonly int AiPickRoleDelayTimeMax;

	public const int __ID__ = 362594639;

	public BanPickConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		DisplayTime = _buf.ReadInt();
		PrepareTime = _buf.ReadInt();
		LockTime = _buf.ReadInt();
		BanTime = _buf.ReadInt();
		AiPickRoleDelayTimeMin = _buf.ReadInt();
		AiPickRoleDelayTimeMax = _buf.ReadInt();
	}

	public static BanPickConfig DeserializeBanPickConfig(ByteBuf _buf)
	{
		return new BanPickConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 362594639;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",displayTime:" + DisplayTime + ",prepareTime:" + PrepareTime + ",lockTime:" + LockTime + ",banTime:" + BanTime + ",aiPickRoleDelayTimeMin:" + AiPickRoleDelayTimeMin + ",aiPickRoleDelayTimeMax:" + AiPickRoleDelayTimeMax + ",}";
	}
}
