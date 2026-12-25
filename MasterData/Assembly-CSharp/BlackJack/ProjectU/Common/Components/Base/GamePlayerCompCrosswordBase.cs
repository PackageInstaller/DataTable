using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCrosswordBase : GamePlayerCompBase, IGamePlayerCompCrosswordBase, IGamePlayerComp, IGamePlayerCrosswordBase
{
	private ICrosswordDataContainerBase _0024TJb;

	private IGamePlayerCompProgressRewardBase _0024uJb;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected GamePlayerCompCrosswordBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024TJb = _0024NrB()._0024qRd();
		IGamePlayerCompOwner gamePlayerCompOwner = _0024NrB();
		_0024uJb = gamePlayerCompOwner._0024aQD<IGamePlayerCompProgressRewardBase>("ProgressReward");
		m_compActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_Crossword)
			{
				m_compBagBase._0024siD(ItemType.ItemType_CrosswordChar, GameFunctionType.GameFunctionType_Crossword);
				_0024TJb._0024MXe();
			}
		};
		_0024uJb._0024LLe(ProgressRewardType.ProgressRewardType_CrosswordSentence, (int p1) => _0024TJb._0024KXe());
		return true;
	}

	public bool _0024CQD(IEnumerable<int> p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_Crossword, out p2))
		{
			return false;
		}
		if (_0024trB() == null)
		{
			p2 = 15000;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024dQD(IEnumerable<int> p1)
	{
		_0024TJb._0024JXe(p1);
		int val = _0024TJb._0024KXe();
		val = Math.Max(val, _0024TJb._0024kXe().Count());
		_0024TJb._0024lXe(val);
	}

	public bool _0024DQD(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_Crossword, out p2))
		{
			return false;
		}
		ConfigDataCrosswordActivityInfo configDataCrosswordActivityInfo = _0024trB();
		if (configDataCrosswordActivityInfo == null)
		{
			p2 = 15000;
			return false;
		}
		if (!configDataCrosswordActivityInfo.LevelIds.Contains(p1))
		{
			p2 = 15001;
			return false;
		}
		if (!_0024TrB(p1))
		{
			p2 = 15002;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024eQD(int p1)
	{
		m_compBattleBase._0024LKd(BattleType.BattleType_Crossword, p1);
	}

	protected bool _0024rrB(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_Crossword, out p2))
		{
			return false;
		}
		ConfigDataCrosswordActivityInfo configDataCrosswordActivityInfo = _0024trB();
		if (configDataCrosswordActivityInfo == null)
		{
			p2 = 15000;
			return false;
		}
		if (!configDataCrosswordActivityInfo.LevelIds.Contains(p1))
		{
			p2 = 15001;
			return false;
		}
		if (!_0024TJb._0024mXe().Contains(p1))
		{
			ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(p1);
			if (!m_compBasicCtxBase._0024BJD(configDataCrosswordLevelInfo.FirstEnergySuccess))
			{
				p2 = 15003;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public void _0024EQD(int p1, bool p2, List<int> p3)
	{
		if (!p2)
		{
			return;
		}
		bool flag = !_0024TJb._0024mXe().Contains(p1);
		_0024TJb._0024LXe(p1);
		if (p3 != null)
		{
			foreach (int item in p3)
			{
				_0024RrB(item);
			}
		}
		ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(p1);
		if (flag && configDataCrosswordLevelInfo.FirstEnergySuccess > 0)
		{
			m_compBasicCtxBase._0024DkD(-configDataCrosswordLevelInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_Crossword, p3: true, p1.ToString());
		}
	}

	public IEnumerable<int> _0024fQD()
	{
		return _0024TJb._0024kXe();
	}

	protected void _0024RrB(int p1)
	{
		if (!m_compBattleBase._0024yKd(p1))
		{
			m_compBattleBase._0024YKd(p1);
		}
	}

	private int _0024srB(int p1)
	{
		return _0024TJb._0024KXe();
	}

	private void _0024SrB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_Crossword)
		{
			m_compBagBase._0024siD(ItemType.ItemType_CrosswordChar, GameFunctionType.GameFunctionType_Crossword);
			_0024TJb._0024MXe();
		}
	}

	protected ConfigDataCrosswordActivityInfo _0024trB()
	{
		LBOperationalActivityBase lBOperationalActivityBase = m_compActivityBase._0024YZD<LBOperationalActivityBase>(OperationalActivityType.OperationalActivityType_Crossword);
		if (lBOperationalActivityBase == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataCrosswordActivityInfo(lBOperationalActivityBase._0024eke());
	}

	protected bool _0024TrB(int p1)
	{
		int num = _0024urB();
		if (num == 0)
		{
			return false;
		}
		ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(p1);
		if (configDataCrosswordLevelInfo == null)
		{
			return false;
		}
		return num >= configDataCrosswordLevelInfo.UnlockDay;
	}

	public int _0024urB()
	{
		LBOperationalActivityBase lBOperationalActivityBase = m_compActivityBase._0024YZD<LBOperationalActivityBase>(OperationalActivityType.OperationalActivityType_Crossword);
		if (lBOperationalActivityBase == null)
		{
			return 0;
		}
		DateTime p = lBOperationalActivityBase._0024Gke();
		p = UnnaturalTimeCalculator._0024bNb(p);
		DateTime dateTime = UnnaturalTimeCalculator._0024bNb(m_compBasicCtxBase._0024PUd());
		if (dateTime < p)
		{
			return 0;
		}
		return (int)(dateTime - p).TotalDays + 1;
	}

	public void _0024FQD()
	{
		_0024TJb._0024MXe();
		_0024uJb._0024mLe(ProgressRewardType.ProgressRewardType_CrosswordSentence);
		ConfigDataCrosswordActivityInfo configDataCrosswordActivityInfo = _0024trB();
		if (configDataCrosswordActivityInfo == null)
		{
			return;
		}
		foreach (int levelId in configDataCrosswordActivityInfo.LevelIds)
		{
			ConfigDataCrosswordLevelInfo configDataCrosswordLevelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(levelId);
			m_compBattleBase._0024ZKd(configDataCrosswordLevelInfo.SceneId, p2: true);
		}
	}
}
