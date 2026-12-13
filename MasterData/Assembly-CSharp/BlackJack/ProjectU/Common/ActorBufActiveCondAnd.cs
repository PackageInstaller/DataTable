using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAnd : ActorBufActiveCondWithActionCtx
{
	protected readonly List<ActorBufActiveCondBase> m_activeConds = new List<ActorBufActiveCondBase>();

	public ActorBufActiveCondAnd(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024uj();
	}

	private void _0024uj()
	{
		_0024Uj(m_conf.CondParam1);
		_0024Uj(m_conf.CondParam2);
		_0024Uj(m_conf.CondParam3);
		_0024Uj(m_conf.CondParam4);
		_0024Uj(m_conf.CondParam5);
		m_activeConds.Sort();
	}

	private void _0024Uj(int _1)
	{
		if (_1 != 0)
		{
			ActorBufActiveCondBase item = ActorBufActiveCondFactory._0024pj(ConfigDataLoader.Instance.GetConfigDataActorBufActiveCondInfo(_1));
			m_activeConds.Add(item);
		}
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		foreach (ActorBufActiveCondBase activeCond in m_activeConds)
		{
			try
			{
				if (!activeCond._0024vj(_1))
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				DebugUtility._0024rdb("ActorBufActiveCondAnd::Check exception:{0} bufFuncType:{1} bufId:{2}", ex, _1._0024VK(), _0024wj());
				return false;
			}
		}
		return true;
	}
}
