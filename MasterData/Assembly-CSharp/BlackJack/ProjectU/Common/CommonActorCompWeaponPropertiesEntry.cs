using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompWeaponPropertiesEntry : CommonActorCompBase, ICommonActorCompWeaponPropertiesEntry, ICommonActorComp, ICommonActorWeaponPropertiesEntry
{
	private IActorCompPropertiesCalc _0024kk;

	public CommonActorCompWeaponPropertiesEntry(ICommonActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024kk = m_owner._0024SHd();
		return true;
	}

	public Fix64 _0024EPC()
	{
		return _0024kk._0024LGC(PropertiesId.PropertiesId_HpMaxWeapon_F);
	}

	public Fix64 _0024fPC()
	{
		return _0024kk._0024LGC(PropertiesId.PropertiesId_PhysicDefendWeapon_F);
	}

	public Fix64 _0024FPC()
	{
		return _0024kk._0024LGC(PropertiesId.PropertiesId_MagicDefendWeapon_F);
	}

	public Fix64 _0024gPC()
	{
		return _0024kk._0024LGC(PropertiesId.PropertiesId_AttackWeapon_F);
	}

	public Fix64 _0024GPC()
	{
		return _0024kk._0024LGC(PropertiesId.PropertiesId_SpiritWeapon_F);
	}

	public Fix64 _0024hPC()
	{
		return _0024kk._0024LGC(PropertiesId.PropertiesId_CriticalRateWeapon_F);
	}
}
