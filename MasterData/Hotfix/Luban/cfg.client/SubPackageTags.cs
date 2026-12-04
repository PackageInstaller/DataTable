using Luban.Serialization;

namespace cfg.client;

public sealed class SubPackageTags : BeanBase
{
	public readonly int Id;

	public readonly string Tag;

	public readonly string Name;

	public readonly string Describe;

	public readonly string Group;

	public readonly string Platform;

	public readonly bool IsEnable;

	public readonly int Baselinetag;

	public const int __ID__ = 1287867330;

	public SubPackageTags(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Tag = _buf.ReadString();
		Name = _buf.ReadString();
		Describe = _buf.ReadString();
		Group = _buf.ReadString();
		Platform = _buf.ReadString();
		IsEnable = _buf.ReadBool();
		Baselinetag = _buf.ReadInt();
	}

	public static SubPackageTags DeserializeSubPackageTags(ByteBuf _buf)
	{
		return new SubPackageTags(_buf);
	}

	public override int GetTypeId()
	{
		return 1287867330;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",tag:" + Tag + ",name:" + Name + ",describe:" + Describe + ",group:" + Group + ",platform:" + Platform + ",isEnable:" + IsEnable + ",baselinetag:" + Baselinetag + ",}";
	}
}
