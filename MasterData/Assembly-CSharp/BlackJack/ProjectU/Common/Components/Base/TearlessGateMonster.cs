using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateMonster : ITearlessGateBufOwner
{
	private TearlessGateBattleGridInfo _0024dqb;

	private IGamePlayerTearlessGateEnv _0024Dqb;

	private List<ITearlessGateBuf> _0024eqb = new List<ITearlessGateBuf>();

	private List<ITearlessGateBuf> _0024Eqb = new List<ITearlessGateBuf>();

	private PropertiesCalculater _0024fqb;

	public ConfigDataTearlessGateBattleEventInfo Config => _0024Bnc()._0024DMb();

	public TearlessGateMonster(TearlessGateBattleGridInfo _1, IGamePlayerTearlessGateEnv _1)
	{
		_0024dqb = _1;
		_0024Dqb = _1;
		_0024anc();
	}

	private void _0024anc()
	{
		_0024fqb = _0024Dqb._0024IOe()._0024ppC() as PropertiesCalculater;
		foreach (int bufId in _0024dqb.BufIds)
		{
			_0024enc(bufId);
		}
		TearlessGatePropertiesProviderBufs tearlessGatePropertiesProviderBufs = new TearlessGatePropertiesProviderBufs();
		tearlessGatePropertiesProviderBufs._0024Jnc(_0024eqb);
		_0024fqb._0024Lw(tearlessGatePropertiesProviderBufs);
	}

	public void _0024Voe(ITearlessGateBuf _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(_1._0024Cpe()).RemoveAfterTrigger)
		{
			_0024Fnc(_1);
		}
	}

	public List<ITearlessGateBuf> _0024woe()
	{
		foreach (ITearlessGateBuf item in _0024Eqb)
		{
			_0024eqb.Remove(item);
		}
		return _0024eqb;
	}

	public Grid2D _0024Woe()
	{
		return _0024Bnc().Pos;
	}

	public void _0024Anc(TearlessGateDamageInfo _1)
	{
		List<TearlessGateBufMonster_DamageChange> list = _0024Dnc<TearlessGateBufMonster_DamageChange>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_DamageChange);
		if (list != null)
		{
			foreach (TearlessGateBufMonster_DamageChange item in list)
			{
				item._0024IMc(_1, this);
			}
		}
		_0024dnc<TearlessGateBufMonster_DamageProtect>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_DamageProtect)?._0024JMc(_1, this);
		_0024dnc<TearlessGateBufMonster_HpLock>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HpLock)?._0024MMc(_1, this);
		_0024dnc<TearlessGateBufMonster_Invincible>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Invincible)?._0024NMc(_1, this);
		_0024Bnc()._0024CMb(_1);
		if (_0024Cnc())
		{
			_1._0024ymb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_Death);
		}
	}

	public void _0024bnc(TearlessGateHealInfo _1)
	{
		_0024Bnc()._0024dMb(_1);
	}

	public TearlessGateBattleGridInfo _0024Bnc()
	{
		return _0024dqb;
	}

	public Fix64 _0024cnc(PropertiesId _1)
	{
		return _0024fqb._0024qFC(_1);
	}

	public bool _0024Cnc()
	{
		return _0024Bnc()._0024BMb();
	}

	public T _0024dnc<T>(TearlessGateBufFuncType _1) where T : TearlessGateBufBase
	{
		foreach (ITearlessGateBuf item in _0024woe())
		{
			if (item._0024dpe() == _1 && item._0024epe())
			{
				return item as T;
			}
		}
		return null;
	}

	public List<T> _0024Dnc<T>(TearlessGateBufFuncType _1) where T : TearlessGateBufBase
	{
		List<T> list = null;
		foreach (ITearlessGateBuf item in _0024woe())
		{
			if (item._0024dpe() == _1 && item._0024epe())
			{
				if (list == null)
				{
					list = new List<T>();
				}
				list.Add(item as T);
			}
		}
		return list;
	}

	private bool _0024enc(int _1)
	{
		if (_0024woe().Exists((ITearlessGateBuf tearlessGateBuf2) => tearlessGateBuf2._0024Cpe() == _1))
		{
			return false;
		}
		ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024fMc(_1, _0024Dqb, this);
		if (tearlessGateBuf == null)
		{
			return false;
		}
		_0024eqb.Add(tearlessGateBuf);
		return true;
	}

	public void _0024Enc(int _1)
	{
		if (_0024enc(_1))
		{
			_0024Dqb._0024hOe(_0024Woe(), _1);
		}
	}

	public void _0024fnc(int _1)
	{
		ITearlessGateBuf tearlessGateBuf = _0024woe().Find((ITearlessGateBuf tearlessGateBuf2) => tearlessGateBuf2._0024Cpe() == _1);
		if (tearlessGateBuf != null)
		{
			_0024Fnc(tearlessGateBuf);
		}
	}

	public void _0024Fnc(ITearlessGateBuf _1)
	{
		_1._0024Epe();
		_0024Eqb.Add(_1);
		_0024Dqb._0024HOe(_0024Woe(), _1._0024Cpe());
	}

	public bool _0024gnc(TearlessGateBufFuncType _1)
	{
		foreach (ITearlessGateBuf item in _0024woe())
		{
			if (item._0024dpe() == _1 && item._0024epe())
			{
				return true;
			}
		}
		return false;
	}

	public void _0024Gnc(TearlessGateStageType _1, bool _1 = true)
	{
		TearlessGateGridState gridState = _0024Bnc().GridState;
		if (gridState != TearlessGateGridState.Init && gridState != TearlessGateGridState.Complete && (!_1 || !_0024Cnc()))
		{
			_0024hnc(_1, TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_ReduceHpOnStageForOtherMonster, _1);
			_0024hnc(_1, TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HealHpOnStageForOtherMonster, _1);
			_0024hnc(_1, TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_SummonMonsterOnStage, _1);
			_0024hnc(_1, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventOnStage, _1);
		}
	}

	private bool _0024hnc(TearlessGateStageType _1, TearlessGateBufFuncType _1, bool _1 = true)
	{
		bool flag = false;
		TearlessGateGridState gridState = _0024Bnc().GridState;
		if ((_1 && _0024Cnc()) || gridState == TearlessGateGridState.Init || gridState == TearlessGateGridState.Complete)
		{
			return true;
		}
		foreach (ITearlessGateBuf item in _0024woe())
		{
			if (item._0024Dpe() == _1 && item._0024dpe() == _1 && item is ITearlessGateBufTriggerAble tearlessGateBufTriggerAble)
			{
				flag |= tearlessGateBufTriggerAble._0024Ppe();
			}
		}
		return flag;
	}

	public void _0024Hnc(Grid2D _1)
	{
		if (Grid2D._0024bfb(_1, _0024Bnc().Pos) || _0024Bnc().GridState != TearlessGateGridState.Reveal || _0024Cnc())
		{
			return;
		}
		foreach (ITearlessGateBuf item in _0024woe())
		{
			if (item._0024dpe() == TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HealHpMaxOnRevealOtherMonster)
			{
				(item as TearlessGateBufMonster_HealHpMaxOnRevealOtherMonster)._0024KMc(_1);
			}
		}
	}

	public bool _0024inc()
	{
		if (!_0024Bnc()._0024Qid())
		{
			return false;
		}
		if (_0024gnc(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_NotSelectable))
		{
			return false;
		}
		List<TearlessGateBufMonster_Invincible> list = _0024Dnc<TearlessGateBufMonster_Invincible>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Invincible);
		if (list != null)
		{
			int num = _0024Bnc()._0024cMb();
			foreach (TearlessGateBufMonster_Invincible item in list)
			{
				if (num <= item._0024oMc())
				{
					return false;
				}
			}
		}
		return true;
	}
}
