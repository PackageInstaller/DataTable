using Luban.Serialization;

namespace cfg.client;

public sealed class SubPackageAssetsGroups : BeanBase
{
	public readonly int Id;

	public readonly string GroupName;

	public readonly int? Describe;

	public readonly string GroupType;

	public readonly string Platform;

	public readonly bool IsEnable;

	public const int __ID__ = -724260384;

	public SubPackageAssetsGroups(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		GroupName = _buf.ReadString();
		if (_buf.ReadBool())
		{
			Describe = _buf.ReadInt();
		}
		else
		{
			Describe = null;
		}
		GroupType = _buf.ReadString();
		Platform = _buf.ReadString();
		IsEnable = _buf.ReadBool();
	}

	public static SubPackageAssetsGroups DeserializeSubPackageAssetsGroups(ByteBuf _buf)
	{
		return new SubPackageAssetsGroups(_buf);
	}

	public override int GetTypeId()
	{
		return -724260384;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",groupName:" + GroupName + ",describe:" + Describe + ",groupType:" + GroupType + ",platform:" + Platform + ",isEnable:" + IsEnable + ",}";
	}
}
