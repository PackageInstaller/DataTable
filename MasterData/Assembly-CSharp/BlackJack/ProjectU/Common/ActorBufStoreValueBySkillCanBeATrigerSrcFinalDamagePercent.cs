using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufBase(_1, _1, _1, _1), IActorBufStoreValue
{
	protected readonly ActorBufStoreValue m_bufStoreValue = new ActorBufStoreValue();

	private int _0024Jj;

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

	protected override void _0024HkC()
	{
		_0024HS();
		TurnsToZero = _0024JS();
	}

	public override void _0024CKC(BattleActorChar _1)
	{
		_0024hS();
	}

	public void _0024gS(int _1)
	{
		if (StoreCurrent <= _0024Jj)
		{
			Fix64 fix = new Fix64(_1) * (new Fix64(_0024iS()) / Formula.Fix64_10000);
			if (fix < Fix64.One)
			{
				fix = Fix64.One;
			}
			StoreCurrent += (int)(long)fix;
			StoreCurrent = ((StoreCurrent > _0024Jj) ? _0024Jj : StoreCurrent);
			StoreBaseForSubEachAction = StoreCurrent;
			TurnsToZero = _0024JS();
			_0024hS();
		}
	}

	public void _0024GS()
	{
		if (TurnsToZero >= 0 && StoreCurrent > 0)
		{
			Fix64 fix = new Fix64(StoreBaseForSubEachAction) * (Fix64.One / new Fix64(_0024JS()));
			StoreCurrent -= (int)(long)fix;
			StoreCurrent = ((StoreCurrent >= 0) ? StoreCurrent : 0);
			TurnsToZero--;
			TurnsToZero = ((TurnsToZero >= 0) ? TurnsToZero : 0);
			if (TurnsToZero == 0)
			{
				StoreCurrent = 0;
			}
			_0024hS();
		}
	}

	public void _0024hS()
	{
		ActorBufBase actorBufBase = m_owner._0024mgC(_0024kS());
		if (actorBufBase != null)
		{
			m_owner._0024rab(m_owner, actorBufBase, _0024NmC());
		}
	}

	public void _0024HS()
	{
		if (_0024IS() == 0)
		{
			_0024Jj = (int)(long)(new Fix64(_0024jS()) / Formula.Fix64_10000 * new Fix64(m_owner._0024zFC()));
		}
	}

	public int _0024iS()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024IS()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public int _0024jS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public int _0024JS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	public int _0024kS()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	public void _0024KS(int _1, bool _1)
	{
		double num = (double)_0024Jj * (double)_1 / 100.0;
		StoreCurrent += (int)num;
		if (StoreCurrent > _0024Jj)
		{
			StoreCurrent = _0024Jj;
		}
		else if (StoreCurrent < 0)
		{
			StoreCurrent = 0;
		}
		StoreBaseForSubEachAction = StoreCurrent;
		if (_1)
		{
			TurnsToZero = _0024JS();
		}
		_0024hS();
	}

	public ActorBufStoreValue _0024NmC()
	{
		return m_bufStoreValue;
	}

	public override void _0024SkC(ActorBufBase _1)
	{
		base._0024SkC(_1);
		if (_1 is ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent actorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent)
		{
			m_bufStoreValue._0024Ys(actorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent.m_bufStoreValue);
		}
		int num = _0024kS();
		this._0024hU(num);
	}
}
