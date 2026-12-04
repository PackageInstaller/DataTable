using Luban.Serialization;

namespace cfg.common;

public sealed class AntiCheatSwitch : BeanBase
{
	public readonly int Id;

	public readonly int IsOn;

	public const int __ID__ = -790217982;

	public AntiCheatSwitch(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		IsOn = _buf.ReadInt();
	}

	public static AntiCheatSwitch DeserializeAntiCheatSwitch(ByteBuf _buf)
	{
		return new AntiCheatSwitch(_buf);
	}

	public override int GetTypeId()
	{
		return -790217982;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",IsOn:" + IsOn + ",}";
	}
}
