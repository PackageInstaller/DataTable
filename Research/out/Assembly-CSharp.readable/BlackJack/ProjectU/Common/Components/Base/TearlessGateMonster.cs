using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateMonster : ITearlessGateBufOwner
{
	private TearlessGateBattleGridInfo _0024AQb;

	private IGamePlayerTearlessGateEnv _0024bQb;

	private List<ITearlessGateBuf> _0024BQb = new List<ITearlessGateBuf>();

	private List<ITearlessGateBuf> _0024cQb = new List<ITearlessGateBuf>();

	private PropertiesCalculater _0024CQb;

	public ConfigDataTearlessGateBattleEventInfo Config => _0024PNc()._0024Jnb();

	public TearlessGateMonster(TearlessGateBattleGridInfo p1, IGamePlayerTearlessGateEnv p2)
	{
		_0024AQb = p1;
		_0024bQb = p2;
		_0024oNc();
	}

	private void _0024oNc()
	{
		_0024CQb = _0024bQb._0024XPe()._0024NqC() as PropertiesCalculater;
		foreach (int bufId in _0024AQb.BufIds)
		{
			_0024sNc(bufId);
		}
		TearlessGatePropertiesProviderBufs tearlessGatePropertiesProviderBufs = new TearlessGatePropertiesProviderBufs();
		tearlessGatePropertiesProviderBufs._0024XNc(_0024BQb);
		_0024CQb._0024nw(tearlessGatePropertiesProviderBufs);
	}

	public void _0024KPe(ITearlessGateBuf p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(p1._0024Rqe()).RemoveAfterTrigger)
		{
			_0024TNc(p1);
		}
	}

	public List<ITearlessGateBuf> _0024lPe()
	{
		foreach (ITearlessGateBuf item in _0024cQb)
		{
			_0024BQb.Remove(item);
		}
		return _0024BQb;
	}

	public Grid2D _0024LPe()
	{
		return _0024PNc().Pos;
	}

	public void _0024ONc(TearlessGateDamageInfo p1)
	{
		List<TearlessGateBufMonster_DamageChange> list = _0024RNc<TearlessGateBufMonster_DamageChange>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_DamageChange);
		if (list != null)
		{
			foreach (TearlessGateBufMonster_DamageChange item in list)
			{
				item._0024Wnc(p1, this);
			}
		}
		_0024rNc<TearlessGateBufMonster_DamageProtect>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_DamageProtect)?._0024Xnc(p1, this);
		_0024rNc<TearlessGateBufMonster_HpLock>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HpLock)?._0024ANc(p1, this);
		_0024rNc<TearlessGateBufMonster_Invincible>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Invincible)?._0024BNc(p1, this);
		_0024PNc()._0024Inb(p1);
		if (_0024QNc())
		{
			p1._0024enb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_Death);
		}
	}

	public void _0024pNc(TearlessGateHealInfo p1)
	{
		_0024PNc()._0024jnb(p1);
	}

	public TearlessGateBattleGridInfo _0024PNc()
	{
		return _0024AQb;
	}

	public Fix64 _0024qNc(PropertiesId p1)
	{
		return _0024CQb._0024LGC(p1);
	}

	public bool _0024QNc()
	{
		return _0024PNc()._0024Hnb();
	}

	public T _0024rNc<T>(TearlessGateBufFuncType p1) where T : TearlessGateBufBase
	{
		foreach (ITearlessGateBuf item in _0024lPe())
		{
			if (item._0024sqe() == p1 && item._0024tqe())
			{
				return item as T;
			}
		}
		return null;
	}

	public List<T> _0024RNc<T>(TearlessGateBufFuncType p1) where T : TearlessGateBufBase
	{
		List<T> list = null;
		foreach (ITearlessGateBuf item in _0024lPe())
		{
			if (item._0024sqe() == p1 && item._0024tqe())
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

	private bool _0024sNc(int p1)
	{
		if (_0024lPe().Exists((ITearlessGateBuf tearlessGateBuf2) => tearlessGateBuf2._0024Rqe() == p1))
		{
			return false;
		}
		ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024tnc(p1, _0024bQb, this);
		if (tearlessGateBuf == null)
		{
			return false;
		}
		_0024BQb.Add(tearlessGateBuf);
		return true;
	}

	public void _0024SNc(int p1)
	{
		if (_0024sNc(p1))
		{
			_0024bQb._0024wPe(_0024LPe(), p1);
		}
	}

	public void _0024tNc(int p1)
	{
		ITearlessGateBuf tearlessGateBuf = _0024lPe().Find((ITearlessGateBuf tearlessGateBuf2) => tearlessGateBuf2._0024Rqe() == p1);
		if (tearlessGateBuf != null)
		{
			_0024TNc(tearlessGateBuf);
		}
	}

	public void _0024TNc(ITearlessGateBuf p1)
	{
		p1._0024Tqe();
		_0024cQb.Add(p1);
		_0024bQb._0024WPe(_0024LPe(), p1._0024Rqe());
	}

	public bool _0024uNc(TearlessGateBufFuncType p1)
	{
		foreach (ITearlessGateBuf item in _0024lPe())
		{
			if (item._0024sqe() == p1 && item._0024tqe())
			{
				return true;
			}
		}
		return false;
	}

	public void _0024UNc(TearlessGateStageType p1, bool p2 = true)
	{
		TearlessGateGridState gridState = _0024PNc().GridState;
		if (gridState != TearlessGateGridState.Init && gridState != TearlessGateGridState.Complete && (!p2 || !_0024QNc()))
		{
			_0024vNc(p1, TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_ReduceHpOnStageForOtherMonster, p2);
			_0024vNc(p1, TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HealHpOnStageForOtherMonster, p2);
			_0024vNc(p1, TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_SummonMonsterOnStage, p2);
			_0024vNc(p1, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventOnStage, p2);
		}
	}

	private bool _0024vNc(TearlessGateStageType p1, TearlessGateBufFuncType p2, bool p3 = true)
	{
		bool flag = false;
		TearlessGateGridState gridState = _0024PNc().GridState;
		if ((p3 && _0024QNc()) || gridState == TearlessGateGridState.Init || gridState == TearlessGateGridState.Complete)
		{
			return true;
		}
		foreach (ITearlessGateBuf item in _0024lPe())
		{
			if (item._0024Sqe() == p1 && item._0024sqe() == p2 && item is ITearlessGateBufTriggerAble tearlessGateBufTriggerAble)
			{
				flag |= tearlessGateBufTriggerAble._0024EQe();
			}
		}
		return flag;
	}

	public void _0024VNc(Grid2D p1)
	{
		if (Grid2D._0024hFb(p1, _0024PNc().Pos) || _0024PNc().GridState != TearlessGateGridState.Reveal || _0024QNc())
		{
			return;
		}
		foreach (ITearlessGateBuf item in _0024lPe())
		{
			if (item._0024sqe() == TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HealHpMaxOnRevealOtherMonster)
			{
				(item as TearlessGateBufMonster_HealHpMaxOnRevealOtherMonster)._0024Ync(p1);
			}
		}
	}

	public bool _0024wNc()
	{
		if (!_0024PNc()._0024Sjd())
		{
			return false;
		}
		if (_0024uNc(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_NotSelectable))
		{
			return false;
		}
		List<TearlessGateBufMonster_Invincible> list = _0024RNc<TearlessGateBufMonster_Invincible>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Invincible);
		if (list != null)
		{
			int num = _0024PNc()._0024inb();
			foreach (TearlessGateBufMonster_Invincible item in list)
			{
				if (num <= item._0024cNc())
				{
					return false;
				}
			}
		}
		return true;
	}
}
