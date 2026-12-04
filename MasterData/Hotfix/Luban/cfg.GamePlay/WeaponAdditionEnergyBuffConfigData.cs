using Luban.Serialization;

namespace cfg.GamePlay;

public sealed class WeaponAdditionEnergyBuffConfigData : AdditionFireLogicConfigData
{
	public readonly int Key;

	public readonly float RecoverAmount;

	public readonly float DecreaseDelayTime;

	public readonly float DecreaseAmount;

	public readonly float IncreaseDmgRate;

	public const int __ID__ = 943797607;

	public WeaponAdditionEnergyBuffConfigData(ByteBuf _buf)
		: base(_buf)
	{
		Key = _buf.ReadInt();
		RecoverAmount = _buf.ReadFloat();
		DecreaseDelayTime = _buf.ReadFloat();
		DecreaseAmount = _buf.ReadFloat();
		IncreaseDmgRate = _buf.ReadFloat();
	}

	public static WeaponAdditionEnergyBuffConfigData DeserializeWeaponAdditionEnergyBuffConfigData(ByteBuf _buf)
	{
		return new WeaponAdditionEnergyBuffConfigData(_buf);
	}

	public override int GetTypeId()
	{
		return 943797607;
	}

	public override void ResolveRef(Tables tables)
	{
		base.ResolveRef(tables);
	}

	public override string ToString()
	{
		return "{ Key:" + Key + ",RecoverAmount:" + RecoverAmount + ",DecreaseDelayTime:" + DecreaseDelayTime + ",DecreaseAmount:" + DecreaseAmount + ",IncreaseDmgRate:" + IncreaseDmgRate + ",}";
	}
}
