using Luban.Serialization;

namespace cfg.GamePlay;

public sealed class WeaponAdditionSpinUpConfigData : AdditionFireLogicConfigData
{
	public readonly int Key;

	public readonly float IncreaseSpeed;

	public readonly float PreStateDecreaseDelayTime;

	public readonly float PreStateDecreaseDelaySpeed;

	public readonly float FullStateDecreaseDelayTime;

	public readonly float FullStateDecreaseDelaySpeed;

	public const int __ID__ = -612580759;

	public WeaponAdditionSpinUpConfigData(ByteBuf _buf)
		: base(_buf)
	{
		Key = _buf.ReadInt();
		IncreaseSpeed = _buf.ReadFloat();
		PreStateDecreaseDelayTime = _buf.ReadFloat();
		PreStateDecreaseDelaySpeed = _buf.ReadFloat();
		FullStateDecreaseDelayTime = _buf.ReadFloat();
		FullStateDecreaseDelaySpeed = _buf.ReadFloat();
	}

	public static WeaponAdditionSpinUpConfigData DeserializeWeaponAdditionSpinUpConfigData(ByteBuf _buf)
	{
		return new WeaponAdditionSpinUpConfigData(_buf);
	}

	public override int GetTypeId()
	{
		return -612580759;
	}

	public override void ResolveRef(Tables tables)
	{
		base.ResolveRef(tables);
	}

	public override string ToString()
	{
		return "{ Key:" + Key + ",IncreaseSpeed:" + IncreaseSpeed + ",PreStateDecreaseDelayTime:" + PreStateDecreaseDelayTime + ",PreStateDecreaseDelaySpeed:" + PreStateDecreaseDelaySpeed + ",FullStateDecreaseDelayTime:" + FullStateDecreaseDelayTime + ",FullStateDecreaseDelaySpeed:" + FullStateDecreaseDelaySpeed + ",}";
	}
}
