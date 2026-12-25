using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class BotGameRewardStaticActorPool : StaticActorPoolBase
{
	private int _0024gab;

	private IGamePlayerCompBotGameBase _0024Gab;

	private IGamePlayerCharacterBase _0024hab;

	private bool _0024Hab;

	public BotGameRewardStaticActorPool(IGamePlayerCharacterBase p1, IGamePlayerCompBotGameBase p2, int p3)
	{
		_0024gab = p3;
		_0024Gab = p2;
		_0024hab = p1;
	}

	public override IEnumerable<IStaticActor> _0024QQd()
	{
		if (!_0024Hab)
		{
			ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_0024gab);
			if (configDataBotGameEntryInfo != null)
			{
				if (configDataBotGameEntryInfo.IsOldWorld())
				{
					foreach (int allowedCharId in configDataBotGameEntryInfo.AllowedCharIds)
					{
						IStaticActor staticActor = _0024hab._0024snD(allowedCharId);
						if (staticActor != null)
						{
							m_staticActors.Add(staticActor);
						}
					}
				}
				else
				{
					foreach (IStaticActor item in _0024hab._0024SnD())
					{
						m_staticActors.Add(item);
					}
				}
			}
			_0024Hab = true;
		}
		return m_staticActors;
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_BotGameReward;
	}

	public override IStaticActor _0024RQd(int p1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_0024gab);
		if (configDataBotGameEntryInfo == null)
		{
			return null;
		}
		if (configDataBotGameEntryInfo.IsOldWorld() && !configDataBotGameEntryInfo.AllowedCharIds.Contains(p1))
		{
			return null;
		}
		IStaticActor staticActor = _0024hab._0024snD(p1);
		if (staticActor != null && _0024Hab)
		{
			IStaticActor staticActor2 = m_staticActors.Find((IStaticActor staticActor3) => staticActor3.GetCharacterId() == p1);
			if (staticActor2 != null)
			{
				m_staticActors.Remove(staticActor2);
			}
			m_staticActors.Add(staticActor);
		}
		return staticActor;
	}
}
