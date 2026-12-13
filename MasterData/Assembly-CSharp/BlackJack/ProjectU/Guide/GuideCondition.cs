using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.Guide;

public abstract class GuideCondition
{
	private List<string> m_paramList = new List<string>();

	protected GamePlayer gamePlayer => (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer;

	public bool Check(string _1, string _1)
	{
		m_paramList.Clear();
		m_paramList.Add(_1);
		m_paramList.Add(_1);
		return OnCheck();
	}

	protected T GetParam<T>(int _1)
	{
		if (_1 >= 0 && _1 < m_paramList.Count && BasicTypeMethodUtility.TryParse<T>(m_paramList.get_Item(_1), out var _2))
		{
			return _2;
		}
		return default;
	}

	protected abstract bool OnCheck();
}
