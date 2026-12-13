using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompWeaponPropertiesEntry : CommonActorCompBase, ICommonActorCompWeaponPropertiesEntry, ICommonActorComp, ICommonActorWeaponPropertiesEntry
{
	private IActorCompPropertiesCalc _0024Jk;

	public CommonActorCompWeaponPropertiesEntry(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024Jk = m_owner._0024QGd();
		return true;
	}

	public Fix64 _0024gOC()
	{
		return _0024Jk._0024qFC(PropertiesId.PropertiesId_HpMaxWeapon_F);
	}

	public Fix64 _0024GOC()
	{
		return _0024Jk._0024qFC(PropertiesId.PropertiesId_PhysicDefendWeapon_F);
	}

	public Fix64 _0024hOC()
	{
		return _0024Jk._0024qFC(PropertiesId.PropertiesId_MagicDefendWeapon_F);
	}

	public Fix64 _0024HOC()
	{
		return _0024Jk._0024qFC(PropertiesId.PropertiesId_AttackWeapon_F);
	}

	public Fix64 _0024iOC()
	{
		return _0024Jk._0024qFC(PropertiesId.PropertiesId_SpiritWeapon_F);
	}

	public Fix64 _0024IOC()
	{
		return _0024Jk._0024qFC(PropertiesId.PropertiesId_CriticalRateWeapon_F);
	}
}
