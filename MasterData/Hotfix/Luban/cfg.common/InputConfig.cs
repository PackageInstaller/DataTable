using Luban.Serialization;

namespace cfg.common;

public sealed class InputConfig : BeanBase
{
	public readonly int Id;

	public readonly bool AutoRunEnable;

	public const int __ID__ = 1318275081;

	public InputConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		AutoRunEnable = _buf.ReadBool();
	}

	public static InputConfig DeserializeInputConfig(ByteBuf _buf)
	{
		return new InputConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1318275081;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",autoRunEnable:" + AutoRunEnable + ",}";
	}
}
