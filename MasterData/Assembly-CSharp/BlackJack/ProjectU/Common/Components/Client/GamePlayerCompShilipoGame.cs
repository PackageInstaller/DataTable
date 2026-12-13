using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompShilipoGame : GamePlayerCompShilipoGameBase, IGamePlayerCompShilipoGame, IGamePlayerCompShilipoGameBase, IGamePlayerComp, IGamePlayerShilipoGameBase, IGamePlayerShilipoGame
{
	private IShilipoGameDataContainer _0024LEb;

	public GamePlayerCompShilipoGame(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024LEb = _0024fQB()._0024Tqd() as IShilipoGameDataContainer;
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public void _0024rAD(Dictionary<int, int> _1)
	{
		int num = _0024LEb._0024tGE();
		_0024LEb._0024TGE(++num);
		int num2 = _0024YHc(_1);
		_0024zHc(num2);
		int num3 = _0024LEb._0024uGE();
		int num4 = 0;
		foreach (int value in _1.Values)
		{
			num4 += value;
		}
		if (num4 > num3)
		{
			_0024LEb._0024UGE(num4);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ShilipoGameHighestKillCountChange, num4));
		}
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.ShilipoGameComplete, 1);
		objectGameEvent._0024chb(0, new Dictionary<int, int>(_1));
		m_compEventPipeBase._0024QsD(objectGameEvent);
	}
}
