using Luban.Serialization;

namespace cfg.client;

public sealed class ErrorCode : BeanBase
{
	public readonly int Id;

	public readonly int? Text;

	public const int __ID__ = 400168338;

	public ErrorCode(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Text = _buf.ReadInt();
		}
		else
		{
			Text = null;
		}
	}

	public static ErrorCode DeserializeErrorCode(ByteBuf _buf)
	{
		return new ErrorCode(_buf);
	}

	public override int GetTypeId()
	{
		return 400168338;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",text:" + Text + ",}";
	}
}
