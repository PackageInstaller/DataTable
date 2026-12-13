using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ChasmDataContainerBase : IChasmDataContainerBase
{
	private ChasmDataSectionBase _0024pRb;

	public virtual void _0024Pve(ChasmDataSectionBase _1)
	{
		_0024pRb = _1;
	}

	public bool _0024Nve(int _1, int _1)
	{
		return _0024Ove(_1)?.m_nodeGetRewards.Contains(_1) ?? false;
	}

	public void _0024ove(int _1, int _1)
	{
		SelfChasmInfo selfChasmInfo = _0024Ove(_1);
		if (selfChasmInfo == null)
		{
			selfChasmInfo = new SelfChasmInfo();
			_0024pRb.m_chasm.Add(_1, selfChasmInfo);
		}
		if (!selfChasmInfo.m_nodeGetRewards.Contains(_1))
		{
			selfChasmInfo.m_nodeGetRewards.Add(_1);
		}
		_0024pRb._0024uGd();
	}

	public SelfChasmInfo _0024Ove(int _1)
	{
		_0024pRb.m_chasm.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024pve()
	{
		foreach (KeyValuePair<int, SelfChasmInfo> item in _0024pRb.m_chasm)
		{
			item.Value.m_nodeGetRewards.Clear();
		}
		_0024pRb._0024uGd();
	}
}
