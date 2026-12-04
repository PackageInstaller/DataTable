using Luban.Serialization;

namespace cfg.common;

public sealed class AntiCheatConfig : BeanBase
{
	public readonly int Id;

	public readonly int DamageDelayDuration;

	public readonly int SuspicionCooldown;

	public readonly int MaxCheatReportsToKick;

	public const int __ID__ = -1255536880;

	public AntiCheatConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		DamageDelayDuration = _buf.ReadInt();
		SuspicionCooldown = _buf.ReadInt();
		MaxCheatReportsToKick = _buf.ReadInt();
	}

	public static AntiCheatConfig DeserializeAntiCheatConfig(ByteBuf _buf)
	{
		return new AntiCheatConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1255536880;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",DamageDelayDuration:" + DamageDelayDuration + ",SuspicionCooldown:" + SuspicionCooldown + ",MaxCheatReportsToKick:" + MaxCheatReportsToKick + ",}";
	}
}
