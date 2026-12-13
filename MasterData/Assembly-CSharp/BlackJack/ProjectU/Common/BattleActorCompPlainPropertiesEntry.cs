using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompPlainPropertiesEntry : BattleActorCompBase, IBattleActorCompPlainPropertiesEntry, IBattleActorComp, ICommonActorComp, IBattleActorPlainPropertiesEntry
{
	private IActorCompPropertiesCalc _0024XK;

	public BattleActorCompPlainPropertiesEntry(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024XK = m_owner._0024hfC();
		return true;
	}

	public Fix64 _0024KHC()
	{
		return _0024XK._0024qFC(PropertiesId.PropertiesId_HpMax_F);
	}

	public Fix64 _0024lHC()
	{
		return _0024XK._0024qFC(PropertiesId.PropertiesId_Attack_F);
	}

	public Fix64 _0024LHC()
	{
		return _0024XK._0024qFC(PropertiesId.PropertiesId_Spirit_F);
	}

	public Fix64 _0024mHC()
	{
		return _0024XK._0024qFC(PropertiesId.PropertiesId_Speed_F);
	}

	public Fix64 _0024MHC()
	{
		return _0024XK._0024qFC(PropertiesId.PropertiesId_DodgeRate_F);
	}

	public Fix64 _0024nHC()
	{
		return _0024XK._0024qFC(PropertiesId.PropertiesId_PhysicDefend_F);
	}

	public Fix64 _0024NHC()
	{
		return _0024XK._0024qFC(PropertiesId.PropertiesId_PhysicDamageSub_F);
	}

	public Fix64 _0024oHC()
	{
		return _0024XK._0024qFC(PropertiesId.PropertiesId_MagicDefend_F);
	}

	public Fix64 _0024OHC()
	{
		return _0024XK._0024qFC(PropertiesId.PropertiesId_MagicDamageSub_F);
	}

	public Fix64 _0024pHC()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024PHC()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024hw()
	{
		return _0024XK._0024qFC(PropertiesId.PropertiesId_CriticalRateBase_S);
	}

	public Fix64 _0024qHC()
	{
		return _0024XK._0024qFC(PropertiesId.PropertiesId_CriticalRate_F);
	}

	public Fix64 _0024Hw()
	{
		return _0024XK._0024qFC(PropertiesId.PropertiesId_MovePointMax_F);
	}

	public Fix64 _0024QHC()
	{
		Fix64 fix = _0024Hw() + _0024XK._0024qFC(PropertiesId.PropertiesId_MovePointBonus_D);
		Fix64 fix2 = _0024XK._0024qFC(PropertiesId.PropertiesId_MovePointMax_D);
		if (fix2 == Fix64.Zero)
		{
			return fix;
		}
		return Fix64.Min(fix2, fix);
	}

	public Fix64 _0024rHC()
	{
		return _0024Hw();
	}

	public int _0024RHC()
	{
		return (int)(long)_0024XK._0024qFC(PropertiesId.PropertiesId_AdditionalCommonSkillSelectRange_D);
	}

	public int _0024sHC()
	{
		return (int)(long)_0024XK._0024qFC(PropertiesId.PropertiesId_AdditionalSkillSelectRange_D);
	}

	public int _0024SHC()
	{
		return (int)(long)_0024XK._0024qFC(PropertiesId.PropertiesId_AdditionalSkillEffectRange_D);
	}

	public Fix64 _0024tHC(PropertiesId _1)
	{
		return _0024XK._0024qFC(_1);
	}
}
