using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompClientFuncEntry(IGamePlayerCompOwner _1) : GamePlayerCompClientFuncEntryBase(_1), IGamePlayerCompClientFuncEntry, IGamePlayerCompClientFuncEntryBase, IGamePlayerComp, IGamePlayerClientFuncEntryBase, IGamePlayerClientFuncEntry
{
	private readonly BitArray _0024yCb = new BitArray();

	public bool _0024nUd(ClientFuncEntry _1)
	{
		return _0024yCb.IsBitSet((int)_1);
	}

	public void _0024NUd(IEnumerable<ClientFuncEntry> _1)
	{
		_0024yCb.Clear();
		_0024oUd(_1);
	}

	public void _0024oUd(IEnumerable<ClientFuncEntry> _1)
	{
		foreach (ClientFuncEntry item in _1)
		{
			if (Enum.IsDefined(typeof(ClientFuncEntry), item))
			{
				_0024yCb.SetABit((int)item);
			}
		}
	}
}
