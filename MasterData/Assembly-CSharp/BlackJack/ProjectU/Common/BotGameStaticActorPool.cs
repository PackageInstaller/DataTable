using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class BotGameStaticActorPool : StaticActorPoolBase
{
	private int _0024TXA;

	private IGamePlayerCompBotGameBase _0024uXA;

	private bool _0024UXA;

	public BotGameStaticActorPool(IGamePlayerCompBotGameBase _1, int _1)
	{
		_0024TXA = _1;
		_0024uXA = _1;
	}

	public override IEnumerable<IStaticActor> _0024Lld()
	{
		if (!_0024UXA)
		{
			foreach (IStaticActor item in _0024uXA._0024cFD(_0024TXA))
			{
				m_staticActors.Add(item);
			}
			_0024UXA = true;
		}
		return m_staticActors;
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_BotGame;
	}

	public override bool _0024nld(out EquipSeparatorType _1)
	{
		_1 = EquipSeparatorType.EquipSeparatorType_BotGame;
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_0024TXA);
		if (configDataBotGameEntryInfo == null)
		{
			return false;
		}
		_1 = configDataBotGameEntryInfo.ESType;
		return true;
	}

	public override IStaticActor _0024Mld(int _1)
	{
		IStaticActor staticActor = _0024uXA._0024CFD(_0024TXA, _1);
		if (staticActor != null && _0024UXA)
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
