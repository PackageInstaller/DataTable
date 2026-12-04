using Luban.Serialization;

namespace cfg.common;

public sealed class AutoAimConfig : BeanBase
{
	public readonly int Id;

	public readonly float Distance;

	public readonly float RotationSpeed;

	public readonly int LockType;

	public readonly int ActiveType;

	public const int __ID__ = -2120370923;

	public AutoAimConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Distance = _buf.ReadFloat();
		RotationSpeed = _buf.ReadFloat();
		LockType = _buf.ReadInt();
		ActiveType = _buf.ReadInt();
	}

	public static AutoAimConfig DeserializeAutoAimConfig(ByteBuf _buf)
	{
		return new AutoAimConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -2120370923;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",distance:" + Distance + ",RotationSpeed:" + RotationSpeed + ",LockType:" + LockType + ",ActiveType:" + ActiveType + ",}";
	}
}
