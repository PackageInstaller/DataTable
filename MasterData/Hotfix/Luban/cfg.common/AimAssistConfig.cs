using Luban.Serialization;

namespace cfg.common;

public sealed class AimAssistConfig : BeanBase
{
	public readonly int Id;

	public readonly float LerpSpeed1;

	public readonly float LerpSpeed2;

	public readonly float SlerpSpeed;

	public const int __ID__ = -1687267635;

	public AimAssistConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		LerpSpeed1 = _buf.ReadFloat();
		LerpSpeed2 = _buf.ReadFloat();
		SlerpSpeed = _buf.ReadFloat();
	}

	public static AimAssistConfig DeserializeAimAssistConfig(ByteBuf _buf)
	{
		return new AimAssistConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1687267635;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",LerpSpeed1:" + LerpSpeed1 + ",LerpSpeed2:" + LerpSpeed2 + ",SlerpSpeed:" + SlerpSpeed + ",}";
	}
}
