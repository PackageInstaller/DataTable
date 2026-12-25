using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompShilipoGame : GamePlayerCompShilipoGameBase, IGamePlayerCompShilipoGame, IGamePlayerCompShilipoGameBase, IGamePlayerComp, IGamePlayerShilipoGameBase, IGamePlayerShilipoGame
{
	private IShilipoGameDataContainer _0024jfb;

	public GamePlayerCompShilipoGame(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024jfb = _0024NrB()._0024Vrd() as IShilipoGameDataContainer;
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public void _0024tBD(Dictionary<int, int> p1)
	{
		int num = _0024jfb._0024JiE();
		_0024jfb._0024kiE(++num);
		int p2 = _0024MIc(p1);
		_0024nIc(p2);
		int num2 = _0024jfb._0024KiE();
		int num3 = 0;
		foreach (int value in p1.Values)
		{
			num3 += value;
		}
		if (num3 > num2)
		{
			_0024jfb._0024liE(num3);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ShilipoGameHighestKillCountChange, num3));
		}
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.ShilipoGameComplete, 1);
		objectGameEvent._0024iHb(0, new Dictionary<int, int>(p1));
		m_compEventPipeBase._0024StD(objectGameEvent);
	}
}
