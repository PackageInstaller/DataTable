using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondOr : ActorBufActiveCondWithActionCtx
{
	protected readonly List<ActorBufActiveCondBase> m_activeConds = new List<ActorBufActiveCondBase>();

	public ActorBufActiveCondOr(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024cJ();
	}

	private void _0024cJ()
	{
		_0024CJ(m_conf.CondParam1);
		_0024CJ(m_conf.CondParam2);
		_0024CJ(m_conf.CondParam3);
		_0024CJ(m_conf.CondParam4);
		_0024CJ(m_conf.CondParam5);
		m_activeConds.Sort();
	}

	private void _0024CJ(int p1)
	{
		if (p1 != 0)
		{
			ActorBufActiveCondBase item = ActorBufActiveCondFactory._0024pj(ConfigDataLoader.Instance.GetConfigDataActorBufActiveCondInfo(p1));
			m_activeConds.Add(item);
		}
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		foreach (ActorBufActiveCondBase activeCond in m_activeConds)
		{
			try
			{
				if (activeCond._0024vj(p1))
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				DebugUtility._0024WDb("ActorBufActiveCondOr::Check exception:{0} bufFuncType:{1} bufId:{2}", ex, p1._0024VK(), _0024wj());
				return false;
			}
		}
		return false;
	}
}
