using Luban.Serialization;

namespace cfg.common;

public sealed class GameProgressSelectConfig : BeanBase
{
	public readonly int Id;

	public readonly string DisPlayName;

	public readonly string DisPlayDescribe;

	public readonly string BuffIcon;

	public const int __ID__ = -1182104576;

	public GameProgressSelectConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		DisPlayName = _buf.ReadString();
		DisPlayDescribe = _buf.ReadString();
		BuffIcon = _buf.ReadString();
	}

	public static GameProgressSelectConfig DeserializeGameProgressSelectConfig(ByteBuf _buf)
	{
		return new GameProgressSelectConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1182104576;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",DisPlayName:" + DisPlayName + ",DisPlayDescribe:" + DisPlayDescribe + ",BuffIcon:" + BuffIcon + ",}";
	}
}
