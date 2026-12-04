using Luban.Serialization;

namespace cfg.client;

public sealed class SubPackageAllAssets : BeanBase
{
	public readonly int Id;

	public readonly string PackageName;

	public readonly int PackageShowName;

	public readonly string Describe;

	public readonly bool UseType;

	public readonly string GroupsOrType;

	public readonly string Platform;

	public readonly bool IsEnable;

	public readonly bool IsNecessary;

	public const int __ID__ = -1427134853;

	public SubPackageAllAssets(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		PackageName = _buf.ReadString();
		PackageShowName = _buf.ReadInt();
		Describe = _buf.ReadString();
		UseType = _buf.ReadBool();
		GroupsOrType = _buf.ReadString();
		Platform = _buf.ReadString();
		IsEnable = _buf.ReadBool();
		IsNecessary = _buf.ReadBool();
	}

	public static SubPackageAllAssets DeserializeSubPackageAllAssets(ByteBuf _buf)
	{
		return new SubPackageAllAssets(_buf);
	}

	public override int GetTypeId()
	{
		return -1427134853;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",packageName:" + PackageName + ",packageShowName:" + PackageShowName + ",describe:" + Describe + ",useType:" + UseType + ",groupsOrType:" + GroupsOrType + ",platform:" + Platform + ",isEnable:" + IsEnable + ",isNecessary:" + IsNecessary + ",}";
	}
}
