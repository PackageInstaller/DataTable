using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCrosswordBase : GamePlayerCompBase, IGamePlayerCompCrosswordBase, IGamePlayerComp, IGamePlayerCrosswordBase
{
	private ICrosswordDataContainerBase _0024whb;

	private IGamePlayerCompProgressRewardBase _0024Whb;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected GamePlayerCompCrosswordBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Crossword";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024whb = _0024kPB()._0024lmd();
		IGamePlayerCompOwner gamePlayerCompOwner = _0024kPB();
		_0024Whb = gamePlayerCompOwner._0024ikD<IGamePlayerCompProgressRewardBase>("ProgressReward");
		m_compActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_Crossword)
			{
				m_compBagBase._0024RcD(ItemType.ItemType_CrosswordChar, GameFunctionType.GameFunctionType_Crossword);
				_0024whb._0024Dqe();
			}
		};
		_0024Whb._0024Kee(ProgressRewardType.ProgressRewardType_CrosswordSentence, delegate
		{
			return _0024whb._0024Bqe();
		});
		return true;
	}

	public bool _0024KkD(IEnumerable<int> _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_Crossword, out _1))
		{
			return false;
		}
		if (_0024PPB() == null)
		{
			_1 = 15000;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024lkD(IEnumerable<int> _1)
	{
		_0024whb._0024Aqe(_1);
		int val = _0024whb._0024Bqe();
		val = Math.Max(val, _0024whb._0024bqe().Count());
		_0024whb._0024cqe(val);
	}

	public bool _0024LkD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_Crossword, out _1))
		{
			return false;
		}
		ConfigDataCrosswordActivityInfo configDataCrosswordActivityInfo = _0024PPB();
		if (configDataCrosswordActivityInfo == null)
		{
			_1 = 15000;
			return false;
		}
		if (!configDataCrosswordActivityInfo.LevelIds.Contains(_1))
		{
			_1 = 15001;
			return false;
		}
		if (!_0024qPB(_1))
		{
			_1 = 15002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024mkD(int _1)
	{
		m_compBattleBase._0024Hfd(BattleType.BattleType_Crossword, _1);
	}

	protected bool _0024NPB(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_Crossword, out _1))
		{
			return false;
		}
		ConfigDataCrosswordActivityInfo configDataCrosswordActivityInfo = _0024PPB();
		if (configDataCrosswordActivityInfo == null)
		{
			_1 = 15000;
			return false;
		}
		if (!configDataCrosswordActivityInfo.LevelIds.Contains(_1))
		{
			_1 = 15001;
			return false;
		}
		if (!_0024whb._0024dqe().Contains(_1))
		{
			ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(_1);
			if (!m_compBasicCtxBase._0024bDD(configDataCrosswordLevelInfo.FirstEnergySuccess))
			{
				_1 = 15003;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public void _0024MkD(int _1, bool _1, List<int> _1)
	{
		if (!_1)
		{
			return;
		}
		bool flag = !_0024whb._0024dqe().Contains(_1);
		_0024whb._0024Cqe(_1);
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				_0024oPB(item);
			}
		}
		ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(_1);
		if (flag && configDataCrosswordLevelInfo.FirstEnergySuccess > 0)
		{
			m_compBasicCtxBase._0024deD(-configDataCrosswordLevelInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_Crossword, _1: true, _1.ToString());
		}
	}

	public IEnumerable<int> _0024nkD()
	{
		return _0024whb._0024bqe();
	}

	protected void _0024oPB(int _1)
	{
		if (!m_compBattleBase._0024ufd(_1))
		{
			m_compBattleBase._0024Ufd(_1);
		}
	}

	private int _0024OPB(int _1)
	{
		return _0024whb._0024Bqe();
	}

	private void _0024pPB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_Crossword)
		{
			m_compBagBase._0024RcD(ItemType.ItemType_CrosswordChar, GameFunctionType.GameFunctionType_Crossword);
			_0024whb._0024Dqe();
		}
	}

	protected ConfigDataCrosswordActivityInfo _0024PPB()
	{
		LBOperationalActivityBase lBOperationalActivityBase = m_compActivityBase._0024fTD<LBOperationalActivityBase>(OperationalActivityType.OperationalActivityType_Crossword);
		if (lBOperationalActivityBase == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataCrosswordActivityInfo(lBOperationalActivityBase._0024dCe());
	}

	protected bool _0024qPB(int _1)
	{
		int num = _0024QPB();
		if (num == 0)
		{
			return false;
		}
		ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(_1);
		if (configDataCrosswordLevelInfo == null)
		{
			return false;
		}
		return num >= configDataCrosswordLevelInfo.UnlockDay;
	}

	public int _0024QPB()
	{
		LBOperationalActivityBase lBOperationalActivityBase = m_compActivityBase._0024fTD<LBOperationalActivityBase>(OperationalActivityType.OperationalActivityType_Crossword);
		if (lBOperationalActivityBase == null)
		{
			return 0;
		}
		DateTime dateTime = lBOperationalActivityBase._0024FCe();
		dateTime = UnnaturalTimeCalculator._0024RMb(dateTime);
		DateTime dateTime2 = UnnaturalTimeCalculator._0024RMb(m_compBasicCtxBase._0024Jpd());
		if (dateTime2 < dateTime)
		{
			return 0;
		}
		return (int)(dateTime2 - dateTime).TotalDays + 1;
	}

	public void _0024NkD()
	{
		_0024whb._0024Dqe();
		_0024Whb._0024lee(ProgressRewardType.ProgressRewardType_CrosswordSentence);
		ConfigDataCrosswordActivityInfo configDataCrosswordActivityInfo = _0024PPB();
		if (configDataCrosswordActivityInfo == null)
		{
			return;
		}
		foreach (int levelId in configDataCrosswordActivityInfo.LevelIds)
		{
			ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(levelId);
			m_compBattleBase._0024Vfd(configDataCrosswordLevelInfo.SceneId, _1: true);
		}
	}
}
