using Luban.Serialization;

namespace cfg.AI;

public sealed class AIHatredConfig : BeanBase
{
	public readonly int Id;

	public readonly int HatredDistance;

	public readonly int DistanceCoefficient;

	public readonly int DamageCoefficient;

	public const int __ID__ = -1164116538;

	public AIHatredConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		HatredDistance = _buf.ReadInt();
		DistanceCoefficient = _buf.ReadInt();
		DamageCoefficient = _buf.ReadInt();
	}

	public static AIHatredConfig DeserializeAIHatredConfig(ByteBuf _buf)
	{
		return new AIHatredConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1164116538;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",hatredDistance:" + HatredDistance + ",distanceCoefficient:" + DistanceCoefficient + ",damageCoefficient:" + DamageCoefficient + ",}";
	}
}
