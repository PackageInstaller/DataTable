using Luban.Serialization;

namespace cfg.common;

public sealed class Vec3 : BeanBase
{
	public readonly float X;

	public readonly float Y;

	public readonly float Z;

	public const int __ID__ = -1970919070;

	public Vec3(ByteBuf _buf)
	{
		X = _buf.ReadFloat();
		Y = _buf.ReadFloat();
		Z = _buf.ReadFloat();
	}

	public static Vec3 DeserializeVec3(ByteBuf _buf)
	{
		return new Vec3(_buf);
	}

	public override int GetTypeId()
	{
		return -1970919070;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ x:" + X + ",y:" + Y + ",z:" + Z + ",}";
	}
}
