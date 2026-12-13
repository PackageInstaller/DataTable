using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ChasmDataContainerBase : IChasmDataContainerBase
{
	private ChasmDataSectionBase _0024SOb;

	public virtual void _0024VOe(ChasmDataSectionBase _1)
	{
		_0024SOb = _1;
	}

	public bool _0024TOe(int _1, int _1)
	{
		return _0024UOe(_1)?.m_nodeGetRewards.Contains(_1) ?? false;
	}

	public void _0024uOe(int _1, int _1)
	{
		SelfChasmInfo selfChasmInfo = _0024UOe(_1);
		if (selfChasmInfo == null)
		{
			selfChasmInfo = new SelfChasmInfo();
			_0024SOb.m_chasm.Add(_1, selfChasmInfo);
		}
		if (!selfChasmInfo.m_nodeGetRewards.Contains(_1))
		{
			selfChasmInfo.m_nodeGetRewards.Add(_1);
		}
		_0024SOb._0024scd();
	}

	public SelfChasmInfo _0024UOe(int _1)
	{
		_0024SOb.m_chasm.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024vOe()
	{
		foreach (KeyValuePair<int, SelfChasmInfo> item in _0024SOb.m_chasm)
		{
			item.Value.m_nodeGetRewards.Clear();
		}
		_0024SOb._0024scd();
	}
}
