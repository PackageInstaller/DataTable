using Luban.Serialization;

namespace cfg.common;

public sealed class ChaRotate : BeanBase
{
	public readonly int Id;

	public readonly string StateName;

	public readonly int Min;

	public readonly int Max;

	public readonly int Speed;

	public const int __ID__ = -1088300876;

	public ChaRotate(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		StateName = _buf.ReadString();
		Min = _buf.ReadInt();
		Max = _buf.ReadInt();
		Speed = _buf.ReadInt();
	}

	public static ChaRotate DeserializeChaRotate(ByteBuf _buf)
	{
		return new ChaRotate(_buf);
	}

	public override int GetTypeId()
	{
		return -1088300876;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",stateName:" + StateName + ",min:" + Min + ",max:" + Max + ",speed:" + Speed + ",}";
	}
}
