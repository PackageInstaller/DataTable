using Luban.Serialization;

namespace cfg;

public sealed class AI_Movement : BeanBase
{
	public readonly float WalkSpeed;

	public readonly float RunSpeed;

	public readonly float SprintSpeed;

	public readonly float Acceleration;

	public readonly float Deceleration;

	public readonly float Weight;

	public const int __ID__ = 2048146182;

	public AI_Movement(ByteBuf _buf)
	{
		WalkSpeed = _buf.ReadFloat();
		RunSpeed = _buf.ReadFloat();
		SprintSpeed = _buf.ReadFloat();
		Acceleration = _buf.ReadFloat();
		Deceleration = _buf.ReadFloat();
		Weight = _buf.ReadFloat();
	}

	public static AI_Movement DeserializeAI_Movement(ByteBuf _buf)
	{
		return new AI_Movement(_buf);
	}

	public override int GetTypeId()
	{
		return 2048146182;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ walkSpeed:" + WalkSpeed + ",runSpeed:" + RunSpeed + ",sprintSpeed:" + SprintSpeed + ",acceleration:" + Acceleration + ",deceleration:" + Deceleration + ",weight:" + Weight + ",}";
	}
}
