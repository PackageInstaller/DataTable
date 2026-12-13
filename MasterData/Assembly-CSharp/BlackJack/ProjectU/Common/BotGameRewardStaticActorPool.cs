using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class BotGameRewardStaticActorPool : StaticActorPoolBase
{
	private int _0024IZA;

	private IGamePlayerCompBotGameBase _0024jZA;

	private IGamePlayerCharacterBase _0024JZA;

	private bool _0024kZA;

	public BotGameRewardStaticActorPool(IGamePlayerCharacterBase _1, IGamePlayerCompBotGameBase _1, int _1)
	{
		_0024IZA = _1;
		_0024jZA = _1;
		_0024JZA = _1;
	}

	public override IEnumerable<IStaticActor> _0024OPd()
	{
		if (!_0024kZA)
		{
			ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_0024IZA);
			if (configDataBotGameEntryInfo != null)
			{
				if (configDataBotGameEntryInfo.IsOldWorld())
				{
					foreach (int allowedCharId in configDataBotGameEntryInfo.AllowedCharIds)
					{
						IStaticActor staticActor = _0024JZA._0024qmD(allowedCharId);
						if (staticActor != null)
						{
							m_staticActors.Add(staticActor);
						}
					}
				}
				else
				{
					foreach (IStaticActor item in _0024JZA._0024QmD())
					{
						m_staticActors.Add(item);
					}
				}
			}
			_0024kZA = true;
		}
		return m_staticActors;
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_BotGameReward;
	}

	public override IStaticActor _0024PPd(int _1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_0024IZA);
		if (configDataBotGameEntryInfo == null)
		{
			return null;
		}
		if (configDataBotGameEntryInfo.IsOldWorld() && !configDataBotGameEntryInfo.AllowedCharIds.Contains(_1))
		{
			return null;
		}
		IStaticActor staticActor = _0024JZA._0024qmD(_1);
		if (staticActor != null && _0024kZA)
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
