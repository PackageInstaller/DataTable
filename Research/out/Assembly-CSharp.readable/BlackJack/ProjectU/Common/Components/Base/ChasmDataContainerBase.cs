using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ChasmDataContainerBase : IChasmDataContainerBase
{
	private ChasmDataSectionBase _0024Lsb;

	public virtual void _0024EWe(ChasmDataSectionBase p1)
	{
		_0024Lsb = p1;
	}

	public bool _0024CWe(int p1, int p2)
	{
		return _0024DWe(p1)?.m_nodeGetRewards.Contains(p2) ?? false;
	}

	public void _0024dWe(int p1, int p2)
	{
		SelfChasmInfo selfChasmInfo = _0024DWe(p1);
		if (selfChasmInfo == null)
		{
			selfChasmInfo = new SelfChasmInfo();
			_0024Lsb.m_chasm.Add(p1, selfChasmInfo);
		}
		if (!selfChasmInfo.m_nodeGetRewards.Contains(p2))
		{
			selfChasmInfo.m_nodeGetRewards.Add(p2);
		}
		_0024Lsb._0024wHd();
	}

	public SelfChasmInfo _0024DWe(int p1)
	{
		_0024Lsb.m_chasm.TryGetValue(p1, out var value);
		return value;
	}

	public void _0024eWe()
	{
		foreach (KeyValuePair<int, SelfChasmInfo> item in _0024Lsb.m_chasm)
		{
			item.Value.m_nodeGetRewards.Clear();
		}
		_0024Lsb._0024wHd();
	}
}
