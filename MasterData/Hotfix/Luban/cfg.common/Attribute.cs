using Luban.Serialization;

namespace cfg.common;

public sealed class Attribute : BeanBase
{
	public readonly int Id;

	public readonly int Alias;

	public readonly string Name;

	public readonly int AttributeType;

	public readonly int DataType;

	public readonly int DisplayType;

	public readonly int? Description;

	public readonly int AttributeMax;

	public readonly int AttributeMin;

	public readonly int Icon;

	public const int __ID__ = -1736696263;

	public Attribute(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Alias = _buf.ReadInt();
		Name = _buf.ReadString();
		AttributeType = _buf.ReadInt();
		DataType = _buf.ReadInt();
		DisplayType = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Description = _buf.ReadInt();
		}
		else
		{
			Description = null;
		}
		AttributeMax = _buf.ReadInt();
		AttributeMin = _buf.ReadInt();
		Icon = _buf.ReadInt();
	}

	public static Attribute DeserializeAttribute(ByteBuf _buf)
	{
		return new Attribute(_buf);
	}

	public override int GetTypeId()
	{
		return -1736696263;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",alias:" + Alias + ",name:" + Name + ",attributeType:" + AttributeType + ",dataType:" + DataType + ",displayType:" + DisplayType + ",description:" + Description + ",attributeMax:" + AttributeMax + ",attributeMin:" + AttributeMin + ",icon:" + Icon + ",}";
	}
}
