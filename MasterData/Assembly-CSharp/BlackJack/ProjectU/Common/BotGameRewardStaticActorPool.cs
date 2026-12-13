using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class BotGameRewardStaticActorPool : StaticActorPoolBase
{
	private int _0024RXA;

	private IGamePlayerCompBotGameBase _0024sXA;

	private IGamePlayerCharacterBase _0024SXA;

	private bool _0024tXA;

	public BotGameRewardStaticActorPool(IGamePlayerCharacterBase _1, IGamePlayerCompBotGameBase _1, int _1)
	{
		_0024RXA = _1;
		_0024sXA = _1;
		_0024SXA = _1;
	}

	public override IEnumerable<IStaticActor> _0024Lld()
	{
		if (!_0024tXA)
		{
			ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_0024RXA);
			if (configDataBotGameEntryInfo != null)
			{
				if (configDataBotGameEntryInfo.IsOldWorld())
				{
					foreach (int allowedCharId in configDataBotGameEntryInfo.AllowedCharIds)
					{
						IStaticActor staticActor = _0024SXA._0024ahD(allowedCharId);
						if (staticActor != null)
						{
							m_staticActors.Add(staticActor);
						}
					}
				}
				else
				{
					foreach (IStaticActor item in _0024SXA._0024AhD())
					{
						m_staticActors.Add(item);
					}
				}
			}
			_0024tXA = true;
		}
		return m_staticActors;
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_BotGameReward;
	}

	public override IStaticActor _0024Mld(int _1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_0024RXA);
		if (configDataBotGameEntryInfo == null)
		{
			return null;
		}
		if (configDataBotGameEntryInfo.IsOldWorld() && !configDataBotGameEntryInfo.AllowedCharIds.Contains(_1))
		{
			return null;
		}
		IStaticActor staticActor = _0024SXA._0024ahD(_1);
		if (staticActor != null && _0024tXA)
		{
			IStaticActor staticActor2 = m_staticActors.Find((IStaticActor staticActor3) => staticActor3.GetCharacterId() == _1);
			if (staticActor2 != null)
			{
				m_staticActors.Remove(staticActor2);
			}
			m_staticActors.Add(staticActor);
		}
		return staticActor;
	}
}
