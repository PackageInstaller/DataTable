using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public abstract class BattleActorSouShenCharacterBase : BattleActorPlayer
{
	protected BattleSouShenCard m_instanceCardInfo;

	protected BattleActorSouShenCharacterBase(ConfigDataCharacterInfo p1)
		: base(p1)
	{
	}

	public override bool _0024BJC(BattleActorSourceType p1, IBattleActorCharacterDataContainer p2, IBattleActorEnv p3, Dictionary<PropertiesId, Fix64> p4 = null)
	{
		if (!base._0024BJC(p1, p2, p3, p4))
		{
			return false;
		}
		_0024gHA(0);
		return true;
	}

	protected override ICommonActorCompWeapon _0024QFC()
	{
		return base._0024QFC();
	}

	protected override ICommonActorCompEquip _0024rFC()
	{
		return base._0024rFC();
	}

	protected override ICommonActorCompInnerPower _0024tFC()
	{
		return base._0024tFC();
	}

	protected override ICommonActorCompFetterGroup _0024TFC()
	{
		return base._0024TFC();
	}

	protected override ICommonActorCompDivineWeapon _0024uFC()
	{
		return base._0024uFC();
	}

	protected override ICommonActorCompStargazing _0024sFC()
	{
		return base._0024sFC();
	}

	protected override ICommonActorCompStarCrystal _0024UFC()
	{
		return base._0024UFC();
	}

	public override void _0024bhC(BattleActorBase p1, DamageSourceInfo p2)
	{
		if (m_actorEnv is IBattleCompOwner battleCompOwner)
		{
			IBattleCompSouShenCardGroup battleCompSouShenCardGroup = battleCompOwner._0024Ded();
			if (battleCompSouShenCardGroup != null)
			{
				ControllerId p3 = _0024cGC()._0024CiA();
				battleCompSouShenCardGroup._0024nWC(p3, m_instanceCardInfo);
			}
		}
		base._0024bhC(p1, p2);
		m_instanceCardInfo._0024MmA(null);
	}

	protected override IBattleActorCompFaBaoEquip _0024eJC()
	{
		return new BattleActorCompFaBaoEquipFake(this);
	}

	public override void _0024KkC()
	{
		if (m_actorEnv is IBattleCompOwner battleCompOwner)
		{
			IBattleCompSouShenCardGroup battleCompSouShenCardGroup = battleCompOwner._0024Ded();
			if (battleCompSouShenCardGroup != null)
			{
				ControllerId p = _0024cGC()._0024CiA();
				m_instanceCardInfo._0024MmA(null);
				battleCompSouShenCardGroup._0024NWC(p, m_instanceCardInfo);
			}
		}
		base._0024KkC();
	}

	protected void _0024gHA(int p1)
	{
		_0024UgC(p1);
		m_compAction._0024hkC(p1 == 0);
	}

	public void _0024GHA(BattleSouShenCard p1)
	{
		if (m_instanceCardInfo == null)
		{
			m_instanceCardInfo = p1;
			_0024MvC();
		}
	}

	public BattleSouShenCard _0024hHA()
	{
		return m_instanceCardInfo;
	}

	protected virtual void _0024MvC()
	{
	}

	protected virtual bool _0024nvC()
	{
		ControllerId p = _0024cGC()._0024CiA();
		return m_actorEnv._0024Qgd(p, this);
	}

	protected void _0024HHA()
	{
		if (_0024nvC())
		{
			_0024gHA(1);
			this._0024hAb();
			this._0024sAb(this, p3: true);
			this._0024hAb();
		}
	}
}
