using Luban.Serialization;

namespace cfg.common;

public sealed class UserParam : BeanBase
{
	public readonly int Id;

	public readonly int DataType;

	public readonly string Enum;

	public readonly int? Desc;

	public readonly int? Explain;

	public readonly int Icon;

	public readonly int IconContent;

	public readonly int IconLayer;

	public readonly string Parameter;

	public const int __ID__ = -1424664801;

	public UserParam(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		DataType = _buf.ReadInt();
		Enum = _buf.ReadString();
		if (_buf.ReadBool())
		{
			Desc = _buf.ReadInt();
		}
		else
		{
			Desc = null;
		}
		if (_buf.ReadBool())
		{
			Explain = _buf.ReadInt();
		}
		else
		{
			Explain = null;
		}
		Icon = _buf.ReadInt();
		IconContent = _buf.ReadInt();
		IconLayer = _buf.ReadInt();
		Parameter = _buf.ReadString();
	}

	public static UserParam DeserializeUserParam(ByteBuf _buf)
	{
		return new UserParam(_buf);
	}

	public override int GetTypeId()
	{
		return -1424664801;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",dataType:" + DataType + ",enum:" + Enum + ",desc:" + Desc + ",explain:" + Explain + ",icon:" + Icon + ",iconContent:" + IconContent + ",iconLayer:" + IconLayer + ",parameter:" + Parameter + ",}";
	}
}
