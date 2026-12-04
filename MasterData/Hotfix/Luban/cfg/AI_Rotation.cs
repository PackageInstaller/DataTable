using Luban.Serialization;

namespace cfg;

public sealed class AI_Rotation : BeanBase
{
	public readonly float RotationSpeed;

	public readonly float NotMovingRotationSpeed;

	public const int __ID__ = 2111523285;

	public AI_Rotation(ByteBuf _buf)
	{
		RotationSpeed = _buf.ReadFloat();
		NotMovingRotationSpeed = _buf.ReadFloat();
	}

	public static AI_Rotation DeserializeAI_Rotation(ByteBuf _buf)
	{
		return new AI_Rotation(_buf);
	}

	public override int GetTypeId()
	{
		return 2111523285;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ rotationSpeed:" + RotationSpeed + ",notMovingRotationSpeed:" + NotMovingRotationSpeed + ",}";
	}
}
