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
		int num = _0024Ek._0024vrC();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		if (configDataCharacterInfo.ShieldId > 0)
		{
			_0024Dk = ConfigDataLoader.Instance.GetConfigDataBattleActorShieldInfo(configDataCharacterInfo.ShieldId);
		}
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024ek = m_owner._0024QGd();
		if (_0024xoC() && _0024Dk.ShieldHpAddByHpMaxPercent > 0)
		{
			_0024fk = new SimplePropertiesProvider(new CommonPropertyInfo[1]
			{
				new CommonPropertyInfo(PropertiesId.PropertiesId_ShieldHpAddByHpMaxPercent, _0024Dk.ShieldHpAddByHpMaxPercent)
			});
			m_owner._0024QGd()._0024VoC(_0024fk);
			m_owner._0024hfC()._0024VoC(_0024fk);
		}
		return true;
	}

	public bool _0024xoC()
	{
		return _0024Dk != null;
	}

	public int _0024XoC()
	{
		if (!_0024xoC())
		{
			return 0;
		}
		return (int)(long)_0024ek._0024qFC(PropertiesId.PropertiesId_ShieldHpMax_F);
	}

	public ConfigDataBattleActorShieldInfo _0024yoC()
	{
		return _0024Dk;
	}
}
