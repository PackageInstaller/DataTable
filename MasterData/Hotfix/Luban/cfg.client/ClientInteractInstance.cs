using Luban.Serialization;

namespace cfg.client;

public sealed class ClientInteractInstance : BeanBase
{
	public readonly int Id;

	public readonly int DisplayParam;

	public readonly int? ArName;

	public readonly int AudioTag;

	public const int __ID__ = -714577799;

	public ClientInteractInstance(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		DisplayParam = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			ArName = _buf.ReadInt();
		}
		else
		{
			ArName = null;
		}
		AudioTag = _buf.ReadInt();
	}

	public static ClientInteractInstance DeserializeClientInteractInstance(ByteBuf _buf)
	{
		return new ClientInteractInstance(_buf);
	}

	public override int GetTypeId()
	{
		return -714577799;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",DisplayParam:" + DisplayParam + ",ArName:" + ArName + ",AudioTag:" + AudioTag + ",}";
	}
}
