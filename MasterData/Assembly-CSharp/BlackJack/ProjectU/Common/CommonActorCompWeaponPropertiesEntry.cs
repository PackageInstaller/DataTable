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

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024Jk = m_owner._0024Ocd();
		return true;
	}

	public Fix64 _0024JkC()
	{
		return _0024Jk._0024ubC(PropertiesId.PropertiesId_HpMaxWeapon_F);
	}

	public Fix64 _0024kkC()
	{
		return _0024Jk._0024ubC(PropertiesId.PropertiesId_PhysicDefendWeapon_F);
	}

	public Fix64 _0024KkC()
	{
		return _0024Jk._0024ubC(PropertiesId.PropertiesId_MagicDefendWeapon_F);
	}

	public Fix64 _0024lkC()
	{
		return _0024Jk._0024ubC(PropertiesId.PropertiesId_AttackWeapon_F);
	}

	public Fix64 _0024LkC()
	{
		return _0024Jk._0024ubC(PropertiesId.PropertiesId_SpiritWeapon_F);
	}

	public Fix64 _0024mkC()
	{
		return _0024Jk._0024ubC(PropertiesId.PropertiesId_CriticalRateWeapon_F);
	}
}
