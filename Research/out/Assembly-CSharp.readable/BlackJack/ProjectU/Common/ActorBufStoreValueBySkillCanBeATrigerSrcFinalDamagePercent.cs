using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufBase(p1, p2, p3, p4), IActorBufStoreValue
{
	protected readonly ActorBufStoreValue m_bufStoreValue = new ActorBufStoreValue();

	private int _0024kj;

	public int StoreCurrent
	{
		get
		{
			return m_bufStoreValue.m_storeValue1;
		}
		set
		{
			m_bufStoreValue.m_storeValue1 = value;
		}
	}

	public int StoreBaseForSubEachAction
	{
		get
		{
			return m_bufStoreValue.m_storeValue2;
		}
		set
		{
			m_bufStoreValue.m_storeValue2 = value;
		}
	}

	public int TurnsToZero
	{
		get
		{
			return m_bufStoreValue.m_storeValue3;
		}
		set
		{
			m_bufStoreValue.m_storeValue3 = value;
		}
	}

	protected override void _0024flC()
	{
		_0024IS();
		TurnsToZero = _0024KS();
	}

	public override void _0024aLC(BattleActorChar p1)
	{
		_0024iS();
	}

	public void _0024hS(int p1)
	{
		if (StoreCurrent <= _0024kj)
		{
			Fix64 fix = new Fix64(p1) * (new Fix64(_0024jS()) / Formula.Fix64_10000);
			if (fix < Fix64.One)
			{
				fix = Fix64.One;
			}
			StoreCurrent += (int)(long)fix;
			StoreCurrent = ((StoreCurrent > _0024kj) ? _0024kj : StoreCurrent);
			StoreBaseForSubEachAction = StoreCurrent;
			TurnsToZero = _0024KS();
			_0024iS();
		}
	}

	public void _0024HS()
	{
		if (TurnsToZero >= 0 && StoreCurrent > 0)
		{
			Fix64 fix = new Fix64(StoreBaseForSubEachAction) * (Fix64.One / new Fix64(_0024KS()));
			StoreCurrent -= (int)(long)fix;
			StoreCurrent = ((StoreCurrent >= 0) ? StoreCurrent : 0);
			TurnsToZero--;
			TurnsToZero = ((TurnsToZero >= 0) ? TurnsToZero : 0);
			if (TurnsToZero == 0)
			{
				StoreCurrent = 0;
			}
			_0024iS();
		}
	}

	public void _0024iS()
	{
		ActorBufBase actorBufBase = m_owner._0024ihC(_0024lS());
		if (actorBufBase != null)
		{
			m_owner._0024VAb(m_owner, actorBufBase, _0024lnC());
		}
	}

	public void _0024IS()
	{
		if (_0024JS() == 0)
		{
			_0024kj = (int)(long)(new Fix64(_0024kS()) / Formula.Fix64_10000 * new Fix64(m_owner._0024UGC()));
		}
	}

	public int _0024jS()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024JS()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public int _0024kS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public int _0024KS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	public int _0024lS()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	public void _0024LS(int p1, bool p2)
	{
		double num = (double)_0024kj * (double)p1 / 100.0;
		StoreCurrent += (int)num;
		if (StoreCurrent > _0024kj)
		{
			StoreCurrent = _0024kj;
		}
		else if (StoreCurrent < 0)
		{
			StoreCurrent = 0;
		}
		StoreBaseForSubEachAction = StoreCurrent;
		if (p2)
		{
			TurnsToZero = _0024KS();
		}
		_0024iS();
	}

	public ActorBufStoreValue _0024lnC()
	{
		return m_bufStoreValue;
	}

	public override void _0024qlC(ActorBufBase p1)
	{
		base._0024qlC(p1);
		if (p1 is ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent actorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent)
		{
			m_bufStoreValue._0024Zs(actorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent.m_bufStoreValue);
		}
		int p2 = _0024lS();
		this._0024IU(p2);
	}
}
