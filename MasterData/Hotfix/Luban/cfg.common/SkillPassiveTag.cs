using Luban.Serialization;

namespace cfg.common;

public sealed class SkillPassiveTag : BeanBase
{
	public readonly int Id;

	public readonly int Name;

	public readonly int Desc;

	public readonly int IsSetTag;

	public readonly int Icon;

	public readonly string Color;

	public const int __ID__ = 860058113;

	public SkillPassiveTag(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Name = _buf.ReadInt();
		Desc = _buf.ReadInt();
		IsSetTag = _buf.ReadInt();
		Icon = _buf.ReadInt();
		Color = _buf.ReadString();
	}

	public static SkillPassiveTag DeserializeSkillPassiveTag(ByteBuf _buf)
	{
		return new SkillPassiveTag(_buf);
	}

	public override int GetTypeId()
	{
		return 860058113;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",name:" + Name + ",desc:" + Desc + ",isSetTag:" + IsSetTag + ",icon:" + Icon + ",color:" + Color + ",}";
	}
}
