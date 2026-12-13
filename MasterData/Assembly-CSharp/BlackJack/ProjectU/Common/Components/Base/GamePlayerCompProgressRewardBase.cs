using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompProgressRewardBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompProgressRewardBase, IGamePlayerComp, IGamePlayerProgressRewardBase
{
	private IProgressRewardDataContainerBase _0024Aob;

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
		IGamePlayerCompOwner gamePlayerCompOwner = _0024fQB();
		_0024Aob = gamePlayerCompOwner._0024FQd();
		m_compFuncOpenBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase != null)
			{
				int num = iLBOperationalActivityBase._0024pIe();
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
						_0024wke(item2);
						_0024Aob._0024FEE(item2);
					}
				}
			}
		};
		return true;
	}

	public bool _0024lce(int _1, int _1, out int _1)
	{
		ConfigDataProgressRewardInfo configDataProgressRewardInfo = ConfigDataLoader.Instance.GetConfigDataProgressRewardInfo(_1);
		if (configDataProgressRewardInfo == null)
		{
			_1 = 13401;
			return false;
		}
		if (!m_compFuncOpenBase._0024bUD(configDataProgressRewardInfo.GameFunctionType, out _1))
		{
			return false;
		}
		if (!configDataProgressRewardInfo.Progress.Contains(_1))
		{
			_1 = 13402;
			return false;
		}
		if (!m_getProgressFunc.TryGetValue(configDataProgressRewardInfo.ProgressRewardType, out var value))
		{
			_1 = int.MinValue;
			return false;
		}
		if (_0024Lce(_1, _1))
		{
			_1 = 13403;
			return false;
		}
		if (value(_1) < _1)
		{
			_1 = 13404;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024Wec(int _1, int _1)
	{
		_0024Aob._0024EEE(_1, _1);
	}

	public bool _0024Lce(int _1, int _1)
	{
		return _0024Aob._0024eEE(_1).Contains(_1);
	}

	private void _0024xec(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1._0024pIe();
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
			_0024wke(item2);
			_0024Aob._0024FEE(item2);
		}
	}

	protected virtual void _0024wke(int _1)
	{
	}

	public void _0024Wke(ProgressRewardType _1, Func<int, int> _1)
	{
		if (m_getProgressFunc.ContainsKey(_1))
		{
			_0024HQB($"GamePlayerCompProgressRewardBase RegisterGetProgressFunc failed, type:{_1} repeat.");
		}
		m_getProgressFunc.set_Item(_1, _1);
	}

	public void _0024xke(ProgressRewardType _1)
	{
		foreach (KeyValuePair<int, ProgressRewardInfo> item in _0024Aob._0024fEE())
		{
			if (ConfigDataLoader.Instance.GetConfigDataProgressRewardInfo(item.Key).ProgressRewardType == _1)
			{
				_0024Aob._0024FEE(item.Key);
				break;
			}
		}
	}
}
