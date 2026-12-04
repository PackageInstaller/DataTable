using Luban.Serialization;

namespace cfg.GamePlay;

public abstract class AdditionFireLogicConfigData : BeanBase
{
	public AdditionFireLogicConfigData(ByteBuf _buf)
	{
	}

	public static AdditionFireLogicConfigData DeserializeAdditionFireLogicConfigData(ByteBuf _buf)
	{
		return _buf.ReadInt() switch
		{
			943797607 => (AdditionFireLogicConfigData)new WeaponAdditionEnergyBuffConfigData(_buf), 
			893443056 => new WeaponAdditionOverheatConfigData(_buf), 
			680762984 => new WeaponAdditionShootSpecialBulletConfigData(_buf), 
			-612580759 => new WeaponAdditionSpinUpConfigData(_buf), 
			_ => throw new SerializationException(), 
		};
	}

	public virtual void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ }";
	}
}
