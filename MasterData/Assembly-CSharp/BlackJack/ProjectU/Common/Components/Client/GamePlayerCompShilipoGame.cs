using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompShilipoGame : GamePlayerCompShilipoGameBase, IGamePlayerCompShilipoGame, IGamePlayerCompShilipoGameBase, IGamePlayerComp, IGamePlayerShilipoGameBase, IGamePlayerShilipoGame
{
	private IShilipoGameDataContainer _0024pCb;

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
		_0024pCb = _0024kPB()._0024QLd() as IShilipoGameDataContainer;
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public void _0024hwd(Dictionary<int, int> _1)
	{
		int num = _0024pCb._0024KaE();
		_0024pCb._0024laE(++num);
		int num2 = _0024zfc(_1);
		_0024Zfc(num2);
		int num3 = _0024pCb._0024LaE();
		int num4 = 0;
		foreach (int value in _1.Values)
		{
			num4 += value;
		}
		if (num4 > num3)
		{
			_0024pCb._0024maE(num4);
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ShilipoGameHighestKillCountChange, num4));
		}
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.ShilipoGameComplete, 1);
		objectGameEvent._0024ZGb(0, new Dictionary<int, int>(_1));
		m_compEventPipeBase._0024AnD(objectGameEvent);
	}
}
