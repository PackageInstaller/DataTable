using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public abstract class BattleActorSouShenCharacterBase : BattleActorPlayer
{
	protected BattleSouShenCard m_instanceCardInfo;

	protected BattleActorSouShenCharacterBase(ConfigDataCharacterInfo _1)
		: base(_1)
	{
	}

	public override bool _0024keC(BattleActorSourceType _1, IBattleActorCharacterDataContainer _1, IBattleActorEnv _1, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		if (!base._0024keC(_1, _1, _1, _1))
		{
			return false;
		}
		_0024UhA(0);
		return true;
	}

	protected override ICommonActorCompWeapon _0024ZaC()
	{
		return base._0024ZaC();
	}

	protected override ICommonActorCompEquip _0024aAC()
	{
		return base._0024aAC();
	}

	protected override ICommonActorCompInnerPower _0024cAC()
	{
		return base._0024cAC();
	}

	protected override ICommonActorCompFetterGroup _0024CAC()
	{
		return base._0024CAC();
	}

	protected override ICommonActorCompDivineWeapon _0024dAC()
	{
		return base._0024dAC();
	}

	protected override ICommonActorCompStargazing _0024bAC()
	{
		return base._0024bAC();
	}

	protected override ICommonActorCompStarCrystal _0024DAC()
	{
		return base._0024DAC();
	}

	public override void _0024JBC(BattleActorBase _1, DamageSourceInfo _1)
	{
		if (m_actorEnv is IBattleCompOwner battleCompOwner)
		{
			IBattleCompSouShenCardGroup battleCompSouShenCardGroup = battleCompOwner._0024ZyC();
			if (battleCompSouShenCardGroup != null)
			{
				ControllerId controllerId = _0024KbC()._0024rHA();
				battleCompSouShenCardGroup._0024krC(controllerId, m_instanceCardInfo);
			}
		}
		base._0024JBC(_1, _1);
		m_instanceCardInfo._0024sLA(null);
	}

	protected override IBattleActorCompFaBaoEquip _0024MeC()
	{
		return new BattleActorCompFaBaoEquipFake(this);
	}

	public override void _0024SEC()
	{
		if (m_actorEnv is IBattleCompOwner battleCompOwner)
		{
			IBattleCompSouShenCardGroup battleCompSouShenCardGroup = battleCompOwner._0024ZyC();
			if (battleCompSouShenCardGroup != null)
			{
				ControllerId controllerId = _0024KbC()._0024rHA();
				m_instanceCardInfo._0024sLA(null);
				battleCompSouShenCardGroup._0024KrC(controllerId, m_instanceCardInfo);
			}
		}
		base._0024SEC();
	}

	protected void _0024UhA(int _1)
	{
		_0024dbC(_1);
		m_compAction._0024pEC(_1 == 0);
	}

	public void _0024vhA(BattleSouShenCard _1)
	{
		if (m_instanceCardInfo == null)
		{
			m_instanceCardInfo = _1;
			_0024OPC();
		}
	}

	public BattleSouShenCard _0024VhA()
	{
		return m_instanceCardInfo;
	}

	protected virtual void _0024OPC()
	{
	}

	protected virtual bool _0024pPC()
	{
		ControllerId controllerId = _0024KbC()._0024rHA();
		return m_actorEnv._0024MAd(controllerId, this);
	}

	protected void _0024whA()
	{
		if (_0024pPC())
		{
			_0024UhA(1);
			this._0024bab();
			this._0024mab(this, _1: true);
			this._0024bab();
		}
	}
}
