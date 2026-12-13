using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompShield : CommonActorCompBase, ICommonActorCompShield, ICommonActorComp, ICommonActorShield
{
	private ConfigDataBattleActorShieldInfo _0024Dk;

	private IActorCompPropertiesCalc _0024ek;

	private ICommonActorBasicDataContainer _0024Ek;

	private SimplePropertiesProvider _0024fk;

	public CommonActorCompShield(ICommonActorCompOwner _1, ICommonActorBasicDataContainer _1)
		: base(_1)
	{
		_0024Ek = _1;
		int num = _0024Ek._0024yMC();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		if (configDataCharacterInfo.ShieldId > 0)
		{
			_0024Dk = ConfigDataLoader.Instance.GetConfigDataBattleActorShieldInfo(configDataCharacterInfo.ShieldId);
		}
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024ek = m_owner._0024Ocd();
		if (_0024AkC() && _0024Dk.ShieldHpAddByHpMaxPercent > 0)
		{
			_0024fk = new SimplePropertiesProvider(new CommonPropertyInfo[1]
			{
				new CommonPropertyInfo(PropertiesId.PropertiesId_ShieldHpAddByHpMaxPercent, _0024Dk.ShieldHpAddByHpMaxPercent)
			});
			m_owner._0024Ocd()._0024zJC(_0024fk);
			m_owner._0024lAC()._0024zJC(_0024fk);
		}
		return true;
	}

	public bool _0024AkC()
	{
		return _0024Dk != null;
	}

	public int _0024bkC()
	{
		if (!_0024AkC())
		{
			return 0;
		}
		return (int)(long)_0024ek._0024ubC(PropertiesId.PropertiesId_ShieldHpMax_F);
	}

	public ConfigDataBattleActorShieldInfo _0024BkC()
	{
		return _0024Dk;
	}
}
