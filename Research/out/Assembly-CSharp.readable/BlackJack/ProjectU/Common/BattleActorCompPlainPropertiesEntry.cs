using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompPlainPropertiesEntry : BattleActorCompBase, IBattleActorCompPlainPropertiesEntry, IBattleActorComp, ICommonActorComp, IBattleActorPlainPropertiesEntry
{
	private IActorCompPropertiesCalc _0024yK;

	public BattleActorCompPlainPropertiesEntry(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024yK = m_owner._0024CgC();
		return true;
	}

	public Fix64 _0024GIC()
	{
		return _0024yK._0024LGC(PropertiesId.PropertiesId_HpMax_F);
	}

	public Fix64 _0024hIC()
	{
		return _0024yK._0024LGC(PropertiesId.PropertiesId_Attack_F);
	}

	public Fix64 _0024HIC()
	{
		return _0024yK._0024LGC(PropertiesId.PropertiesId_Spirit_F);
	}

	public Fix64 _0024iIC()
	{
		return _0024yK._0024LGC(PropertiesId.PropertiesId_Speed_F);
	}

	public Fix64 _0024IIC()
	{
		return _0024yK._0024LGC(PropertiesId.PropertiesId_DodgeRate_F);
	}

	public Fix64 _0024jIC()
	{
		return _0024yK._0024LGC(PropertiesId.PropertiesId_PhysicDefend_F);
	}

	public Fix64 _0024JIC()
	{
		return _0024yK._0024LGC(PropertiesId.PropertiesId_PhysicDamageSub_F);
	}

	public Fix64 _0024kIC()
	{
		return _0024yK._0024LGC(PropertiesId.PropertiesId_MagicDefend_F);
	}

	public Fix64 _0024KIC()
	{
		return _0024yK._0024LGC(PropertiesId.PropertiesId_MagicDamageSub_F);
	}

	public Fix64 _0024lIC()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024LIC()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024Iw()
	{
		return _0024yK._0024LGC(PropertiesId.PropertiesId_CriticalRateBase_S);
	}

	public Fix64 _0024mIC()
	{
		return _0024yK._0024LGC(PropertiesId.PropertiesId_CriticalRate_F);
	}

	public Fix64 _0024jw()
	{
		return _0024yK._0024LGC(PropertiesId.PropertiesId_MovePointMax_F);
	}

	public Fix64 _0024MIC()
	{
		Fix64 fix = _0024jw() + _0024yK._0024LGC(PropertiesId.PropertiesId_MovePointBonus_D);
		Fix64 fix2 = _0024yK._0024LGC(PropertiesId.PropertiesId_MovePointMax_D);
		if (fix2 == Fix64.Zero)
		{
			return fix;
		}
		return Fix64.Min(fix2, fix);
	}

	public Fix64 _0024nIC()
	{
		return _0024jw();
	}

	public int _0024NIC()
	{
		return (int)(long)_0024yK._0024LGC(PropertiesId.PropertiesId_AdditionalCommonSkillSelectRange_D);
	}

	public int _0024oIC()
	{
		return (int)(long)_0024yK._0024LGC(PropertiesId.PropertiesId_AdditionalSkillSelectRange_D);
	}

	public int _0024OIC()
	{
		return (int)(long)_0024yK._0024LGC(PropertiesId.PropertiesId_AdditionalSkillEffectRange_D);
	}

	public Fix64 _0024pIC(PropertiesId p1)
	{
		return _0024yK._0024LGC(p1);
	}
}
