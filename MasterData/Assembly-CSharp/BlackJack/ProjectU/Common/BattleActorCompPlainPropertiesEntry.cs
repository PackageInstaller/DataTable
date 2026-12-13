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

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024XK = m_owner._0024lAC();
		return true;
	}

	public Fix64 _0024pdC()
	{
		return _0024XK._0024ubC(PropertiesId.PropertiesId_HpMax_F);
	}

	public Fix64 _0024PdC()
	{
		return _0024XK._0024ubC(PropertiesId.PropertiesId_Attack_F);
	}

	public Fix64 _0024qdC()
	{
		return _0024XK._0024ubC(PropertiesId.PropertiesId_Spirit_F);
	}

	public Fix64 _0024QdC()
	{
		return _0024XK._0024ubC(PropertiesId.PropertiesId_Speed_F);
	}

	public Fix64 _0024rdC()
	{
		return _0024XK._0024ubC(PropertiesId.PropertiesId_DodgeRate_F);
	}

	public Fix64 _0024RdC()
	{
		return _0024XK._0024ubC(PropertiesId.PropertiesId_PhysicDefend_F);
	}

	public Fix64 _0024sdC()
	{
		return _0024XK._0024ubC(PropertiesId.PropertiesId_PhysicDamageSub_F);
	}

	public Fix64 _0024SdC()
	{
		return _0024XK._0024ubC(PropertiesId.PropertiesId_MagicDefend_F);
	}

	public Fix64 _0024tdC()
	{
		return _0024XK._0024ubC(PropertiesId.PropertiesId_MagicDamageSub_F);
	}

	public Fix64 _0024TdC()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024udC()
	{
		return Fix64.Zero;
	}

	public Fix64 _0024Hw()
	{
		return _0024XK._0024ubC(PropertiesId.PropertiesId_CriticalRateBase_S);
	}

	public Fix64 _0024UdC()
	{
		return _0024XK._0024ubC(PropertiesId.PropertiesId_CriticalRate_F);
	}

	public Fix64 _0024iw()
	{
		return _0024XK._0024ubC(PropertiesId.PropertiesId_MovePointMax_F);
	}

	public Fix64 _0024vdC()
	{
		Fix64 fix = _0024iw() + _0024XK._0024ubC(PropertiesId.PropertiesId_MovePointBonus_D);
		Fix64 fix2 = _0024XK._0024ubC(PropertiesId.PropertiesId_MovePointMax_D);
		if (fix2 == Fix64.Zero)
		{
			return fix;
		}
		return Fix64.Min(fix2, fix);
	}

	public Fix64 _0024VdC()
	{
		return _0024iw();
	}

	public int _0024wdC()
	{
		return (int)(long)_0024XK._0024ubC(PropertiesId.PropertiesId_AdditionalCommonSkillSelectRange_D);
	}

	public int _0024WdC()
	{
		return (int)(long)_0024XK._0024ubC(PropertiesId.PropertiesId_AdditionalSkillSelectRange_D);
	}

	public int _0024xdC()
	{
		return (int)(long)_0024XK._0024ubC(PropertiesId.PropertiesId_AdditionalSkillEffectRange_D);
	}

	public Fix64 _0024XdC(PropertiesId _1)
	{
		return _0024XK._0024ubC(_1);
	}
}
