using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRedPointBase : GamePlayerCompBase, IGamePlayerCompRedPointBase, IGamePlayerComp, IGamePlayerRedPointBase
{
	protected IRedPointDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected GamePlayerCompRedPointBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_dcBase = _0024NrB()._0024wRd();
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public bool _0024Dee()
	{
		return m_dcBase._0024dgE();
	}

	public RedPointCharSetUpInfo _0024eee()
	{
		return m_dcBase._0024DgE();
	}

	public bool _0024Eee(int p1, out bool p2, out bool p3, out Dictionary<int, bool> p4)
	{
		RedPointCharSetUpInfo redPointCharSetUpInfo = m_dcBase._0024DgE();
		p2 = redPointCharSetUpInfo.CloseAllCharsRedPoint;
		p4 = new Dictionary<int, bool>();
		p3 = false;
		if (!redPointCharSetUpInfo.SpecialCharsRedPoint.TryGetValue(p1, out p3))
		{
			return false;
		}
		if (redPointCharSetUpInfo.CharSetupInfo.TryGetValue(p1, out var value) && value != null)
		{
			foreach (KeyValuePair<int, bool> item in value)
			{
				p4.set_Item(item.Key, item.Value);
			}
		}
		return true;
	}

	public bool _0024fee(RedPointCharSetUpInfo p1, out int p2)
	{
		p2 = 0;
		if (p1 == null)
		{
			p2 = -33;
			return false;
		}
		if (p1.CharSetupInfo.Count != p1.SpecialCharsRedPoint.Count)
		{
			p2 = -33;
			return false;
		}
		foreach (KeyValuePair<int, Dictionary<int, bool>> item in p1.CharSetupInfo)
		{
			if (!p1.SpecialCharsRedPoint.ContainsKey(item.Key))
			{
				p2 = -33;
				return false;
			}
			Dictionary<int, bool> value = item.Value;
			if (value == null || value.Count != RedPointCharSetUpInfo.s_supportedRedPoint.Count)
			{
				p2 = -33;
				return false;
			}
			foreach (KeyValuePair<int, bool> item2 in value)
			{
				if (!RedPointCharSetUpInfo.s_supportedRedPoint.Contains((GameFunctionType)item2.Key))
				{
					p2 = -33;
					return false;
				}
			}
		}
		return true;
	}

	public void _0024Fee(RedPointCharSetUpInfo p1)
	{
		if (p1 != null)
		{
			m_dcBase._0024egE(p1);
		}
	}
}
