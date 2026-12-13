using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateMonster : ITearlessGateBufOwner
{
	private TearlessGateBattleGridInfo _0024CNb;

	private IGamePlayerTearlessGateEnv _0024dNb;

	private List<ITearlessGateBuf> _0024DNb = new List<ITearlessGateBuf>();

	private List<ITearlessGateBuf> _0024eNb = new List<ITearlessGateBuf>();

	private PropertiesCalculater _0024ENb;

	public ConfigDataTearlessGateBattleEventInfo Config => _0024cKc()._0024aMb();

	public TearlessGateMonster(TearlessGateBattleGridInfo _1, IGamePlayerTearlessGateEnv _1)
	{
		_0024CNb = _1;
		_0024dNb = _1;
		_0024AKc();
	}

	private void _0024AKc()
	{
		_0024ENb = _0024dNb._0024Wie()._0024SKC() as PropertiesCalculater;
		foreach (int bufId in _0024CNb.BufIds)
		{
			_0024EKc(bufId);
		}
		TearlessGatePropertiesProviderBufs tearlessGatePropertiesProviderBufs = new TearlessGatePropertiesProviderBufs();
		tearlessGatePropertiesProviderBufs._0024kKc(_0024DNb);
		_0024ENb._0024mw(tearlessGatePropertiesProviderBufs);
	}

	public void _0024Jie(ITearlessGateBuf _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(_1._0024QIe()).RemoveAfterTrigger)
		{
			_0024gKc(_1);
		}
	}

	public List<ITearlessGateBuf> _0024kie()
	{
		foreach (ITearlessGateBuf item in _0024eNb)
		{
			_0024DNb.Remove(item);
		}
		return _0024DNb;
	}

	public Grid2D _0024Kie()
	{
		return _0024cKc().Pos;
	}

	public void _0024bKc(TearlessGateDamageInfo _1)
	{
		List<TearlessGateBufMonster_DamageChange> list = _0024eKc<TearlessGateBufMonster_DamageChange>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_DamageChange);
		if (list != null)
		{
			foreach (TearlessGateBufMonster_DamageChange item in list)
			{
				item._0024jkc(_1, this);
			}
		}
		_0024DKc<TearlessGateBufMonster_DamageProtect>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_DamageProtect)?._0024kkc(_1, this);
		_0024DKc<TearlessGateBufMonster_HpLock>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HpLock)?._0024nkc(_1, this);
		_0024DKc<TearlessGateBufMonster_Invincible>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Invincible)?._0024okc(_1, this);
		_0024cKc()._0024zmb(_1);
		if (_0024dKc())
		{
			_1._0024Umb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_Death);
		}
	}

	public void _0024BKc(TearlessGateHealInfo _1)
	{
		_0024cKc()._0024Zmb(_1);
	}

	public TearlessGateBattleGridInfo _0024cKc()
	{
		return _0024CNb;
	}

	public Fix64 _0024CKc(PropertiesId _1)
	{
		return _0024ENb._0024ubC(_1);
	}

	public bool _0024dKc()
	{
		return _0024cKc()._0024ymb();
	}

	public T _0024DKc<T>(TearlessGateBufFuncType _1) where T : TearlessGateBufBase
	{
		foreach (ITearlessGateBuf item in _0024kie())
		{
			if (item._0024rIe() == _1 && item._0024sIe())
			{
				return item as T;
			}
		}
		return null;
	}

	public List<T> _0024eKc<T>(TearlessGateBufFuncType _1) where T : TearlessGateBufBase
	{
		List<T> list = null;
		foreach (ITearlessGateBuf item in _0024kie())
		{
			if (item._0024rIe() == _1 && item._0024sIe())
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

	private bool _0024EKc(int _1)
	{
		if (_0024kie().Exists((ITearlessGateBuf tearlessGateBuf2) => tearlessGateBuf2._0024QIe() == _1))
		{
			return false;
		}
		ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024Fkc(_1, _0024dNb, this);
		if (tearlessGateBuf == null)
		{
			return false;
		}
		_0024DNb.Add(tearlessGateBuf);
		return true;
	}

	public void _0024fKc(int _1)
	{
		if (_0024EKc(_1))
		{
			_0024dNb._0024vie(_0024Kie(), _1);
		}
	}

	public void _0024FKc(int _1)
	{
		ITearlessGateBuf tearlessGateBuf = _0024kie().Find((ITearlessGateBuf tearlessGateBuf2) => tearlessGateBuf2._0024QIe() == _1);
		if (tearlessGateBuf != null)
		{
			_0024gKc(tearlessGateBuf);
		}
	}

	public void _0024gKc(ITearlessGateBuf _1)
	{
		_1._0024SIe();
		_0024eNb.Add(_1);
		_0024dNb._0024Vie(_0024Kie(), _1._0024QIe());
	}

	public bool _0024GKc(TearlessGateBufFuncType _1)
	{
		foreach (ITearlessGateBuf item in _0024kie())
		{
			if (item._0024rIe() == _1 && item._0024sIe())
			{
				return true;
			}
		}
		return false;
	}

	public void _0024hKc(TearlessGateStageType _1, bool _1 = true)
	{
		TearlessGateGridState gridState = _0024cKc().GridState;
		if (gridState != TearlessGateGridState.Init && gridState != TearlessGateGridState.Complete && (!_1 || !_0024dKc()))
		{
			_0024HKc(_1, TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_ReduceHpOnStageForOtherMonster, _1);
			_0024HKc(_1, TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HealHpOnStageForOtherMonster, _1);
			_0024HKc(_1, TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_SummonMonsterOnStage, _1);
			_0024HKc(_1, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventOnStage, _1);
		}
	}

	private bool _0024HKc(TearlessGateStageType _1, TearlessGateBufFuncType _1, bool _1 = true)
	{
		bool flag = false;
		TearlessGateGridState gridState = _0024cKc().GridState;
		if ((_1 && _0024dKc()) || gridState == TearlessGateGridState.Init || gridState == TearlessGateGridState.Complete)
		{
			return true;
		}
		foreach (ITearlessGateBuf item in _0024kie())
		{
			if (item._0024RIe() == _1 && item._0024rIe() == _1 && item is ITearlessGateBufTriggerAble tearlessGateBufTriggerAble)
			{
				flag |= tearlessGateBufTriggerAble._0024Dje();
			}
		}
		return flag;
	}

	public void _0024iKc(Grid2D _1)
	{
		if (Grid2D._0024ZEb(_1, _0024cKc().Pos) || _0024cKc().GridState != TearlessGateGridState.Reveal || _0024dKc())
		{
			return;
		}
		foreach (ITearlessGateBuf item in _0024kie())
		{
			if (item._0024rIe() == TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HealHpMaxOnRevealOtherMonster)
			{
				(item as TearlessGateBufMonster_HealHpMaxOnRevealOtherMonster)._0024lkc(_1);
			}
		}
	}

	public bool _0024IKc()
	{
		if (!_0024cKc()._0024ODd())
		{
			return false;
		}
		if (_0024GKc(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_NotSelectable))
		{
			return false;
		}
		List<TearlessGateBufMonster_Invincible> list = _0024eKc<TearlessGateBufMonster_Invincible>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Invincible);
		if (list != null)
		{
			int num = _0024cKc()._0024Ymb();
			foreach (TearlessGateBufMonster_Invincible item in list)
			{
				if (num <= item._0024Okc())
				{
					return false;
				}
			}
		}
		return true;
	}
}
