using Luban.Serialization;

namespace cfg.common;

public sealed class EnergyProgressConfig : BeanBase
{
	public readonly int Id;

	public readonly string Note;

	public readonly int EnergyType;

	public readonly float TirrgerValue;

	public readonly float MinValue;

	public readonly float Cooldown;

	public readonly int MaxTriggerNum;

	public readonly int TriggerIncreasePercent;

	public readonly float DecreasePreDuration;

	public readonly float DecreaseRate;

	public const int __ID__ = -2108742470;

	public EnergyProgressConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Note = _buf.ReadString();
		EnergyType = _buf.ReadInt();
		TirrgerValue = _buf.ReadFloat();
		MinValue = _buf.ReadFloat();
		Cooldown = _buf.ReadFloat();
		MaxTriggerNum = _buf.ReadInt();
		TriggerIncreasePercent = _buf.ReadInt();
		DecreasePreDuration = _buf.ReadFloat();
		DecreaseRate = _buf.ReadFloat();
	}

	public static EnergyProgressConfig DeserializeEnergyProgressConfig(ByteBuf _buf)
	{
		return new EnergyProgressConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -2108742470;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",note:" + Note + ",energyType:" + EnergyType + ",tirrgerValue:" + TirrgerValue + ",minValue:" + MinValue + ",cooldown:" + Cooldown + ",maxTriggerNum:" + MaxTriggerNum + ",triggerIncreasePercent:" + TriggerIncreasePercent + ",decreasePreDuration:" + DecreasePreDuration + ",decreaseRate:" + DecreaseRate + ",}";
	}
}
