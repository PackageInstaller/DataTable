using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompProgressRewardBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompProgressRewardBase, IGamePlayerComp, IGamePlayerProgressRewardBase
{
	private IProgressRewardDataContainerBase _0024yob;

	protected Dictionary<ProgressRewardType, Func<int, int>> m_getProgressFunc = new Dictionary<ProgressRewardType, Func<int, int>>();

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	public override string GetName()
	{
		return "ProgressReward";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		IGamePlayerCompOwner gamePlayerCompOwner = _0024NrB();
		_0024yob = gamePlayerCompOwner._0024HRd();
		m_compFuncOpenBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1 != null)
			{
				int num = p1._0024eke();
				HashSet<int> hashSet = null;
				foreach (KeyValuePair<int, ConfigDataProgressRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataProgressRewardInfo())
				{
					ConfigDataProgressRewardInfo configDataProgressRewardInfo = ConfigDataLoader.Instance.GetConfigDataProgressRewardInfo(item.Key);
					if (configDataProgressRewardInfo != null && configDataProgressRewardInfo.ActivityID != 0 && configDataProgressRewardInfo.ActivityID == num)
					{
						if (hashSet == null)
						{
							hashSet = new HashSet<int>();
						}
						hashSet.Add(item.Key);
					}
				}
				if (hashSet != null)
				{
					foreach (int item2 in hashSet)
					{
						_0024lLe(item2);
						_0024yob._0024wFE(item2);
					}
				}
			}
		};
		return true;
	}

	public bool _0024nde(int p1, int p2, out int p3)
	{
		ConfigDataProgressRewardInfo configDataProgressRewardInfo = ConfigDataLoader.Instance.GetConfigDataProgressRewardInfo(p1);
		if (configDataProgressRewardInfo == null)
		{
			p3 = 13401;
			return false;
		}
		if (!m_compFuncOpenBase._0024dVD(configDataProgressRewardInfo.GameFunctionType, out p3))
		{
			return false;
		}
		if (!configDataProgressRewardInfo.Progress.Contains(p2))
		{
			p3 = 13402;
			return false;
		}
		if (!m_getProgressFunc.TryGetValue(configDataProgressRewardInfo.ProgressRewardType, out var value))
		{
			p3 = int.MinValue;
			return false;
		}
		if (_0024Nde(p1, p2))
		{
			p3 = 13403;
			return false;
		}
		if (value(p1) < p2)
		{
			p3 = 13404;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected void _0024Kfc(int p1, int p2)
	{
		_0024yob._0024vFE(p1, p2);
	}

	public bool _0024Nde(int p1, int p2)
	{
		return _0024yob._0024UFE(p1).Contains(p2);
	}

	private void _0024lfc(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return;
		}
		int num = p1._0024eke();
		HashSet<int> hashSet = null;
		foreach (KeyValuePair<int, ConfigDataProgressRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataProgressRewardInfo())
		{
			ConfigDataProgressRewardInfo configDataProgressRewardInfo = ConfigDataLoader.Instance.GetConfigDataProgressRewardInfo(item.Key);
			if (configDataProgressRewardInfo != null && configDataProgressRewardInfo.ActivityID != 0 && configDataProgressRewardInfo.ActivityID == num)
			{
				if (hashSet == null)
				{
					hashSet = new HashSet<int>();
				}
				hashSet.Add(item.Key);
			}
		}
		if (hashSet == null)
		{
			return;
		}
		foreach (int item2 in hashSet)
		{
			_0024lLe(item2);
			_0024yob._0024wFE(item2);
		}
	}

	protected virtual void _0024lLe(int p1)
	{
	}

	public void _0024LLe(ProgressRewardType p1, Func<int, int> p2)
	{
		if (m_getProgressFunc.ContainsKey(p1))
		{
			_0024qrB($"GamePlayerCompProgressRewardBase RegisterGetProgressFunc failed, type:{p1} repeat.");
		}
		m_getProgressFunc.set_Item(p1, p2);
	}

	public void _0024mLe(ProgressRewardType p1)
	{
		foreach (KeyValuePair<int, ProgressRewardInfo> item in _0024yob._0024VFE())
		{
			if (ConfigDataLoader.Instance.GetConfigDataProgressRewardInfo(item.Key).ProgressRewardType == p1)
			{
				_0024yob._0024wFE(item.Key);
				break;
			}
		}
	}
}
