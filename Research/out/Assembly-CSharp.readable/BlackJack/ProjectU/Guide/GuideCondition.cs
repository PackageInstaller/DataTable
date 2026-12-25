using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.Guide;

public abstract class GuideCondition
{
	private List<string> m_paramList = new List<string>();

	protected GamePlayer gamePlayer => (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer;

	public bool Check(string p1, string p2)
	{
		m_paramList.Clear();
		m_paramList.Add(p1);
		m_paramList.Add(p2);
		return OnCheck();
	}

	protected T GetParam<T>(int p1)
	{
		if (p1 >= 0 && p1 < m_paramList.Count && BasicTypeMethodUtility.TryParse<T>(m_paramList.get_Item(p1), out var p2))
		{
			return p2;
		}
		return default;
	}

	protected abstract bool OnCheck();
}
