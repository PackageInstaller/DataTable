using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompShield : CommonActorCompBase, ICommonActorCompShield, ICommonActorComp, ICommonActorShield
{
	private ConfigDataBattleActorShieldInfo _0024ek;

	private IActorCompPropertiesCalc _0024Ek;

	private ICommonActorBasicDataContainer _0024fk;

	private SimplePropertiesProvider _0024Fk;

	public CommonActorCompShield(ICommonActorCompOwner p1, ICommonActorBasicDataContainer p2)
		: base(p1)
	{
		_0024fk = p2;
		int p3 = _0024fk._0024TsC();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3);
		if (configDataCharacterInfo.ShieldId > 0)
		{
			_0024ek = ConfigDataLoader.Instance.GetConfigDataBattleActorShieldInfo(configDataCharacterInfo.ShieldId);
		}
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024Ek = m_owner._0024SHd();
		if (_0024VpC() && _0024ek.ShieldHpAddByHpMaxPercent > 0)
		{
			_0024Fk = new SimplePropertiesProvider(new CommonPropertyInfo[1]
			{
				new CommonPropertyInfo(PropertiesId.PropertiesId_ShieldHpAddByHpMaxPercent, _0024ek.ShieldHpAddByHpMaxPercent)
			});
			m_owner._0024SHd()._0024upC(_0024Fk);
			m_owner._0024CgC()._0024upC(_0024Fk);
		}
		return true;
	}

	public bool _0024VpC()
	{
		return _0024ek != null;
	}

	public int _0024wpC()
	{
		if (!_0024VpC())
		{
			return 0;
		}
		return (int)(long)_0024Ek._0024LGC(PropertiesId.PropertiesId_ShieldHpMax_F);
	}

	public ConfigDataBattleActorShieldInfo _0024WpC()
	{
		return _0024ek;
	}
}
