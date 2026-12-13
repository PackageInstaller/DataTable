using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRedPointBase : GamePlayerCompBase, IGamePlayerCompRedPointBase, IGamePlayerComp, IGamePlayerRedPointBase
{
	protected IRedPointDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected GamePlayerCompRedPointBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "RedPoint";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024uQd();
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public bool _0024vCe()
	{
		return m_dcBase._0024MEE();
	}

	public RedPointCharSetUpInfo _0024VCe()
	{
		return m_dcBase._0024nEE();
	}

	public bool _0024wCe(int _1, out bool _1, out bool _1, out Dictionary<int, bool> _1)
	{
		RedPointCharSetUpInfo redPointCharSetUpInfo = m_dcBase._0024nEE();
		_1 = redPointCharSetUpInfo.CloseAllCharsRedPoint;
		_1 = new Dictionary<int, bool>();
		_1 = false;
		if (!redPointCharSetUpInfo.SpecialCharsRedPoint.TryGetValue(_1, out _1))
		{
			return false;
		}
		if (redPointCharSetUpInfo.CharSetupInfo.TryGetValue(_1, out var value) && value != null)
		{
			foreach (KeyValuePair<int, bool> item in value)
			{
				_1.set_Item(item.Key, item.Value);
			}
		}
		return true;
	}

	public bool _0024WCe(RedPointCharSetUpInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = -33;
			return false;
		}
		if (_1.CharSetupInfo.Count != _1.SpecialCharsRedPoint.Count)
		{
			_1 = -33;
			return false;
		}
		foreach (KeyValuePair<int, Dictionary<int, bool>> item in _1.CharSetupInfo)
		{
			if (!_1.SpecialCharsRedPoint.ContainsKey(item.Key))
			{
				_1 = -33;
				return false;
			}
			Dictionary<int, bool> value = item.Value;
			if (value == null || value.Count != RedPointCharSetUpInfo.s_supportedRedPoint.Count)
			{
				_1 = -33;
				return false;
			}
			foreach (KeyValuePair<int, bool> item2 in value)
			{
				if (!RedPointCharSetUpInfo.s_supportedRedPoint.Contains((GameFunctionType)item2.Key))
				{
					_1 = -33;
					return false;
				}
			}
		}
		return true;
	}

	public void _0024xCe(RedPointCharSetUpInfo _1)
	{
		if (_1 != null)
		{
			m_dcBase._0024NEE(_1);
		}
	}
}
