using Luban.Serialization;

namespace cfg;

public struct vec3(ByteBuf _buf)
{
	public readonly float X = _buf.ReadFloat();

	public readonly float Y = _buf.ReadFloat();

	public readonly float Z = _buf.ReadFloat();

	public static vec3 Deserializevec3(ByteBuf _buf)
	{
		return new vec3(_buf);
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ x:" + X + ",y:" + Y + ",z:" + Z + ",}";
	}
}
