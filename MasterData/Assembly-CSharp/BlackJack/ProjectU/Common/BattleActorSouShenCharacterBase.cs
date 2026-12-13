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

	public override bool _0024FIC(BattleActorSourceType _1, IBattleActorCharacterDataContainer _1, IBattleActorEnv _1, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		if (!base._0024FIC(_1, _1, _1, _1))
		{
			return false;
		}
		_0024RhA(0);
		return true;
	}

	protected override ICommonActorCompWeapon _0024vEC()
	{
		return base._0024vEC();
	}

	protected override ICommonActorCompEquip _0024VEC()
	{
		return base._0024VEC();
	}

	protected override ICommonActorCompInnerPower _0024XEC()
	{
		return base._0024XEC();
	}

	protected override ICommonActorCompFetterGroup _0024yEC()
	{
		return base._0024yEC();
	}

	protected override ICommonActorCompDivineWeapon _0024YEC()
	{
		return base._0024YEC();
	}

	protected override ICommonActorCompStargazing _0024WEC()
	{
		return base._0024WEC();
	}

	protected override ICommonActorCompStarCrystal _0024zEC()
	{
		return base._0024zEC();
	}

	public override void _0024fgC(BattleActorBase _1, DamageSourceInfo _1)
	{
		if (m_actorEnv is IBattleCompOwner battleCompOwner)
		{
			IBattleCompSouShenCardGroup battleCompSouShenCardGroup = battleCompOwner._0024Bdd();
			if (battleCompSouShenCardGroup != null)
			{
				ControllerId controllerId = _0024GFC()._0024oHA();
				battleCompSouShenCardGroup._0024MVC(controllerId, m_instanceCardInfo);
			}
		}
		base._0024fgC(_1, _1);
		m_instanceCardInfo._0024WLA(null);
	}

	protected override IBattleActorCompFaBaoEquip _0024iIC()
	{
		return new BattleActorCompFaBaoEquipFake(this);
	}

	public override void _0024OjC()
	{
		if (m_actorEnv is IBattleCompOwner battleCompOwner)
		{
			IBattleCompSouShenCardGroup battleCompSouShenCardGroup = battleCompOwner._0024Bdd();
			if (battleCompSouShenCardGroup != null)
			{
				ControllerId controllerId = _0024GFC()._0024oHA();
				m_instanceCardInfo._0024WLA(null);
				battleCompSouShenCardGroup._0024nVC(controllerId, m_instanceCardInfo);
			}
		}
		base._0024OjC();
	}

	protected void _0024RhA(int _1)
	{
		_0024zfC(_1);
		m_compAction._0024ljC(_1 == 0);
	}

	public void _0024shA(BattleSouShenCard _1)
	{
		if (m_instanceCardInfo == null)
		{
			m_instanceCardInfo = _1;
			_0024muC();
		}
	}

	public BattleSouShenCard _0024ShA()
	{
		return m_instanceCardInfo;
	}

	protected virtual void _0024muC()
	{
	}

	protected virtual bool _0024MuC()
	{
		ControllerId controllerId = _0024GFC()._0024oHA();
		return m_actorEnv._0024Ofd(controllerId, this);
	}

	protected void _0024thA()
	{
		if (_0024MuC())
		{
			_0024RhA(1);
			this._0024Cab();
			this._0024Nab(this, _1: true);
			this._0024Cab();
		}
	}
}
