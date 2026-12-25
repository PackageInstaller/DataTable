using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class BotGameStaticActorPool : StaticActorPoolBase
{
	private int _0024iab;

	private IGamePlayerCompBotGameBase _0024Iab;

	private bool _0024jab;

	public BotGameStaticActorPool(IGamePlayerCompBotGameBase p1, int p2)
	{
		_0024iab = p2;
		_0024Iab = p1;
	}

	public override IEnumerable<IStaticActor> _0024QQd()
	{
		if (!_0024jab)
		{
			foreach (IStaticActor item in _0024Iab._0024CLD(_0024iab))
			{
				m_staticActors.Add(item);
			}
			_0024jab = true;
		}
		return m_staticActors;
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_BotGame;
	}

	public override bool _0024sQd(out EquipSeparatorType p1)
	{
		p1 = EquipSeparatorType.EquipSeparatorType_BotGame;
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_0024iab);
		if (configDataBotGameEntryInfo == null)
		{
			return false;
		}
		p1 = configDataBotGameEntryInfo.ESType;
		return true;
	}

	public override IStaticActor _0024RQd(int p1)
	{
		IStaticActor staticActor = _0024Iab._0024dLD(_0024iab, p1);
		if (staticActor != null && _0024jab)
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
