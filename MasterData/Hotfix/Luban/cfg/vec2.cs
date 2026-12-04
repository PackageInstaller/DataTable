using Luban.Serialization;

namespace cfg;

public struct vec2(ByteBuf _buf)
{
	public readonly float X = _buf.ReadFloat();

	public readonly float Y = _buf.ReadFloat();

	public static vec2 Deserializevec2(ByteBuf _buf)
	{
		return new vec2(_buf);
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ x:" + X + ",y:" + Y + ",}";
	}
}
