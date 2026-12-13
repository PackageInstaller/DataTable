using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompPropertiesEntry : CommonActorCompBase, ICommonActorCompPropertiesEntry, ICommonActorPropertiesEntry, ICommonActorComp
{
	private IActorCompPropertiesCalc _0024dk;

	public CommonActorCompPropertiesEntry(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024dk = m_owner._0024Ocd();
		return true;
	}

	public Fix64 _0024akC()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_HpMax_F);
	}

	public Fix64 GetAttack()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_Attack_F);
	}

	public Fix64 GetSpirit()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_Spirit_F);
	}

	public Fix64 _0024VAC()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_Speed_F);
	}

	public Fix64 _0024wAC()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_DodgeRate_F);
	}

	public Fix64 _0024WAC()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_PhysicDefend_F);
	}

	public Fix64 _0024xAC()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_PhysicDamageSub_F);
	}

	public Fix64 _0024XAC()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_MagicDefend_F);
	}

	public Fix64 _0024yAC()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_MagicDamageSub_F);
	}

	public Fix64 _0024YAC()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024zAC()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024Zv()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_CriticalRateBase_S);
	}

	public Fix64 _0024ZAC()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_CriticalRate_F);
	}

	public Fix64 _0024abC()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_OugiPowerPointMax_F);
	}

	public Fix64 _0024bbC()
	{
		return _0024dk._0024ubC(PropertiesId.PropertiesId_MovePointMax_F);
	}

	public Fix64 _0024AbC()
	{
		Fix64 fix = _0024bbC() + _0024dk._0024ubC(PropertiesId.PropertiesId_MovePointBonus_D);
		Fix64 fix2 = _0024dk._0024ubC(PropertiesId.PropertiesId_MovePointMax_D);
		if (fix2 == Fix64.Zero)
		{
			return fix;
		}
		return Fix64.Min(fix2, fix);
	}

	public int _0024BbC()
	{
		return (int)(long)_0024dk._0024ubC(PropertiesId.PropertiesId_AdditionalCommonSkillSelectRange_D);
	}

	public int _0024cbC()
	{
		return (int)(long)_0024dk._0024ubC(PropertiesId.PropertiesId_AdditionalSkillSelectRange_D);
	}

	public int _0024CbC()
	{
		return (int)(long)_0024dk._0024ubC(PropertiesId.PropertiesId_AdditionalSkillEffectRange_D);
	}
}
