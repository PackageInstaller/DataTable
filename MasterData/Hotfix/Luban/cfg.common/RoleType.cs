using Luban.Serialization;

namespace cfg.common;

public sealed class RoleType : BeanBase
{
	public readonly int Id;

	public readonly int Type;

	public readonly int TypeDescription;

	public readonly int TypeIcon;

	public readonly int Tag;

	public const int __ID__ = -1569948269;

	public RoleType(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		TypeDescription = _buf.ReadInt();
		TypeIcon = _buf.ReadInt();
		Tag = _buf.ReadInt();
	}

	public static RoleType DeserializeRoleType(ByteBuf _buf)
	{
		return new RoleType(_buf);
	}

	public override int GetTypeId()
	{
		return -1569948269;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Type:" + Type + ",TypeDescription:" + TypeDescription + ",TypeIcon:" + TypeIcon + ",tag:" + Tag + ",}";
	}
}
