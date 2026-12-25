using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompPropertiesEntry : CommonActorCompBase, ICommonActorCompPropertiesEntry, ICommonActorPropertiesEntry, ICommonActorComp
{
	private IActorCompPropertiesCalc _0024Dk;

	public CommonActorCompPropertiesEntry(ICommonActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024Dk = m_owner._0024SHd();
		return true;
	}

	public Fix64 _0024vpC()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_HpMax_F);
	}

	public Fix64 GetAttack()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_Attack_F);
	}

	public Fix64 GetSpirit()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_Spirit_F);
	}

	public Fix64 _0024ngC()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_Speed_F);
	}

	public Fix64 _0024NgC()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_DodgeRate_F);
	}

	public Fix64 _0024ogC()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_PhysicDefend_F);
	}

	public Fix64 _0024OgC()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_PhysicDamageSub_F);
	}

	public Fix64 _0024pgC()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_MagicDefend_F);
	}

	public Fix64 _0024PgC()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_MagicDamageSub_F);
	}

	public Fix64 _0024qgC()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024QgC()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024AV()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_CriticalRateBase_S);
	}

	public Fix64 _0024rgC()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_CriticalRate_F);
	}

	public Fix64 _0024RgC()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_OugiPowerPointMax_F);
	}

	public Fix64 _0024SgC()
	{
		return _0024Dk._0024LGC(PropertiesId.PropertiesId_MovePointMax_F);
	}

	public Fix64 _0024sgC()
	{
		Fix64 fix = _0024SgC() + _0024Dk._0024LGC(PropertiesId.PropertiesId_MovePointBonus_D);
		Fix64 fix2 = _0024Dk._0024LGC(PropertiesId.PropertiesId_MovePointMax_D);
		if (fix2 == Fix64.Zero)
		{
			return fix;
		}
		return Fix64.Min(fix2, fix);
	}

	public int _0024tgC()
	{
		return (int)(long)_0024Dk._0024LGC(PropertiesId.PropertiesId_AdditionalCommonSkillSelectRange_D);
	}

	public int _0024TgC()
	{
		return (int)(long)_0024Dk._0024LGC(PropertiesId.PropertiesId_AdditionalSkillSelectRange_D);
	}

	public int _0024ugC()
	{
		return (int)(long)_0024Dk._0024LGC(PropertiesId.PropertiesId_AdditionalSkillEffectRange_D);
	}
}
