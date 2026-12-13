using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCrosswordBase : GamePlayerCompBase, IGamePlayerCompCrosswordBase, IGamePlayerComp, IGamePlayerCrosswordBase
{
	private ICrosswordDataContainerBase _0024wjb;

	private IGamePlayerCompProgressRewardBase _0024Wjb;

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
		_0024wjb = _0024fQB()._0024oQd();
		IGamePlayerCompOwner gamePlayerCompOwner = _0024fQB();
		_0024Wjb = gamePlayerCompOwner._0024ypD<IGamePlayerCompProgressRewardBase>("ProgressReward");
		m_compActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_Crossword)
			{
				m_compBagBase._0024qhD(ItemType.ItemType_CrosswordChar, GameFunctionType.GameFunctionType_Crossword);
				_0024wjb._0024Xwe();
			}
		};
		_0024Wjb._0024Wke(ProgressRewardType.ProgressRewardType_CrosswordSentence, delegate
		{
			return _0024wjb._0024Vwe();
		});
		return true;
	}

	public bool _0024APD(IEnumerable<int> _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_Crossword, out _1))
		{
			return false;
		}
		if (_0024KQB() == null)
		{
			_1 = 15000;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024bPD(IEnumerable<int> _1)
	{
		_0024wjb._0024Uwe(_1);
		int val = _0024wjb._0024Vwe();
		val = Math.Max(val, _0024wjb._0024vwe().Count());
		_0024wjb._0024wwe(val);
	}

	public bool _0024BPD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_Crossword, out _1))
		{
			return false;
		}
		ConfigDataCrosswordActivityInfo configDataCrosswordActivityInfo = _0024KQB();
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
		if (!_0024lQB(_1))
		{
			_1 = 15002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024cPD(int _1)
	{
		m_compBattleBase._0024JJd(BattleType.BattleType_Crossword, _1);
	}

	protected bool _0024IQB(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_Crossword, out _1))
		{
			return false;
		}
		ConfigDataCrosswordActivityInfo configDataCrosswordActivityInfo = _0024KQB();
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
		if (!_0024wjb._0024xwe().Contains(_1))
		{
			ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(_1);
			if (!m_compBasicCtxBase._0024ZiD(configDataCrosswordLevelInfo.FirstEnergySuccess))
			{
				_1 = 15003;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public void _0024CPD(int _1, bool _1, List<int> _1)
	{
		if (!_1)
		{
			return;
		}
		bool flag = !_0024wjb._0024xwe().Contains(_1);
		_0024wjb._0024Wwe(_1);
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				_0024jQB(item);
			}
		}
		ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(_1);
		if (flag && configDataCrosswordLevelInfo.FirstEnergySuccess > 0)
		{
			m_compBasicCtxBase._0024BjD(-configDataCrosswordLevelInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_Crossword, _1: true, _1.ToString());
		}
	}

	public IEnumerable<int> _0024dPD()
	{
		return _0024wjb._0024vwe();
	}

	protected void _0024jQB(int _1)
	{
		if (!m_compBattleBase._0024wJd(_1))
		{
			m_compBattleBase._0024WJd(_1);
		}
	}

	private int _0024JQB(int _1)
	{
		return _0024wjb._0024Vwe();
	}

	private void _0024kQB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_Crossword)
		{
			m_compBagBase._0024qhD(ItemType.ItemType_CrosswordChar, GameFunctionType.GameFunctionType_Crossword);
			_0024wjb._0024Xwe();
		}
	}

	protected ConfigDataCrosswordActivityInfo _0024KQB()
	{
		LBOperationalActivityBase lBOperationalActivityBase = m_compActivityBase._0024WYD<LBOperationalActivityBase>(OperationalActivityType.OperationalActivityType_Crossword);
		if (lBOperationalActivityBase == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataCrosswordActivityInfo(lBOperationalActivityBase._0024pIe());
	}

	protected bool _0024lQB(int _1)
	{
		int num = _0024LQB();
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

	public int _0024LQB()
	{
		LBOperationalActivityBase lBOperationalActivityBase = m_compActivityBase._0024WYD<LBOperationalActivityBase>(OperationalActivityType.OperationalActivityType_Crossword);
		if (lBOperationalActivityBase == null)
		{
			return 0;
		}
		DateTime dateTime = lBOperationalActivityBase._0024RIe();
		dateTime = UnnaturalTimeCalculator._0024vMb(dateTime);
		DateTime dateTime2 = UnnaturalTimeCalculator._0024vMb(m_compBasicCtxBase._0024NTd());
		if (dateTime2 < dateTime)
		{
			return 0;
		}
		return (int)(dateTime2 - dateTime).TotalDays + 1;
	}

	public void _0024DPD()
	{
		_0024wjb._0024Xwe();
		_0024Wjb._0024xke(ProgressRewardType.ProgressRewardType_CrosswordSentence);
		ConfigDataCrosswordActivityInfo configDataCrosswordActivityInfo = _0024KQB();
		if (configDataCrosswordActivityInfo == null)
		{
			return;
		}
		foreach (int levelId in configDataCrosswordActivityInfo.LevelIds)
		{
			ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(levelId);
			m_compBattleBase._0024XJd(configDataCrosswordLevelInfo.SceneId, _1: true);
		}
	}
}
