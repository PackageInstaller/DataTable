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

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024dk = m_owner._0024QGd();
		return true;
	}

	public Fix64 _0024WoC()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_HpMax_F);
	}

	public Fix64 GetAttack()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_Attack_F);
	}

	public Fix64 GetSpirit()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_Spirit_F);
	}

	public Fix64 _0024RfC()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_Speed_F);
	}

	public Fix64 _0024sfC()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_DodgeRate_F);
	}

	public Fix64 _0024SfC()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_PhysicDefend_F);
	}

	public Fix64 _0024tfC()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_PhysicDamageSub_F);
	}

	public Fix64 _0024TfC()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_MagicDefend_F);
	}

	public Fix64 _0024ufC()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_MagicDamageSub_F);
	}

	public Fix64 _0024UfC()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024vfC()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024zv()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_CriticalRateBase_S);
	}

	public Fix64 _0024VfC()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_CriticalRate_F);
	}

	public Fix64 _0024wfC()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_OugiPowerPointMax_F);
	}

	public Fix64 _0024xfC()
	{
		return _0024dk._0024qFC(PropertiesId.PropertiesId_MovePointMax_F);
	}

	public Fix64 _0024WfC()
	{
		Fix64 fix = _0024xfC() + _0024dk._0024qFC(PropertiesId.PropertiesId_MovePointBonus_D);
		Fix64 fix2 = _0024dk._0024qFC(PropertiesId.PropertiesId_MovePointMax_D);
		if (fix2 == Fix64.Zero)
		{
			return fix;
		}
		return Fix64.Min(fix2, fix);
	}

	public int _0024XfC()
	{
		return (int)(long)_0024dk._0024qFC(PropertiesId.PropertiesId_AdditionalCommonSkillSelectRange_D);
	}

	public int _0024yfC()
	{
		return (int)(long)_0024dk._0024qFC(PropertiesId.PropertiesId_AdditionalSkillSelectRange_D);
	}

	public int _0024YfC()
	{
		return (int)(long)_0024dk._0024qFC(PropertiesId.PropertiesId_AdditionalSkillEffectRange_D);
	}
}
