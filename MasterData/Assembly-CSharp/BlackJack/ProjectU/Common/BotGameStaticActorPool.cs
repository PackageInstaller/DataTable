using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class BotGameStaticActorPool : StaticActorPoolBase
{
	private int _0024KZA;

	private IGamePlayerCompBotGameBase _0024lZA;

	private bool _0024LZA;

	public BotGameStaticActorPool(IGamePlayerCompBotGameBase _1, int _1)
	{
		_0024KZA = _1;
		_0024lZA = _1;
	}

	public override IEnumerable<IStaticActor> _0024OPd()
	{
		if (!_0024LZA)
		{
			foreach (IStaticActor item in _0024lZA._0024AKD(_0024KZA))
			{
				m_staticActors.Add(item);
			}
			_0024LZA = true;
		}
		return m_staticActors;
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_BotGame;
	}

	public override bool _0024qPd(out EquipSeparatorType _1)
	{
		_1 = EquipSeparatorType.EquipSeparatorType_BotGame;
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_0024KZA);
		if (configDataBotGameEntryInfo == null)
		{
			return false;
		}
		_1 = configDataBotGameEntryInfo.ESType;
		return true;
	}

	public override IStaticActor _0024PPd(int _1)
	{
		IStaticActor staticActor = _0024lZA._0024bKD(_0024KZA, _1);
		if (staticActor != null && _0024LZA)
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
