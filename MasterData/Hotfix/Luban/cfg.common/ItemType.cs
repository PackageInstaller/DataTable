using Luban.Serialization;

namespace cfg.common;

public sealed class ItemType : BeanBase
{
	public readonly int Id;

	public readonly string Enum;

	public readonly int? Name;

	public readonly int ShowType;

	public readonly int NumShow;

	public const int __ID__ = -125836880;

	public ItemType(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Enum = _buf.ReadString();
		if (_buf.ReadBool())
		{
			Name = _buf.ReadInt();
		}
		else
		{
			Name = null;
		}
		ShowType = _buf.ReadInt();
		NumShow = _buf.ReadInt();
	}

	public static ItemType DeserializeItemType(ByteBuf _buf)
	{
		return new ItemType(_buf);
	}

	public override int GetTypeId()
	{
		return -125836880;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",enum:" + Enum + ",name:" + Name + ",ShowType:" + ShowType + ",numShow:" + NumShow + ",}";
	}
}
