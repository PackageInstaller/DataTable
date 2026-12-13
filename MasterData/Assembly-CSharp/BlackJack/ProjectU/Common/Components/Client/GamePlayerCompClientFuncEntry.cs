using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompClientFuncEntry(IGamePlayerCompOwner _1) : GamePlayerCompClientFuncEntryBase(_1), IGamePlayerCompClientFuncEntry, IGamePlayerCompClientFuncEntryBase, IGamePlayerComp, IGamePlayerClientFuncEntryBase, IGamePlayerClientFuncEntry
{
	private readonly BitArray _0024Cbb = new BitArray();

	public bool _0024jqd(ClientFuncEntry _1)
	{
		return _0024Cbb.IsBitSet((int)_1);
	}

	public void _0024Jqd(IEnumerable<ClientFuncEntry> _1)
	{
		_0024Cbb.Clear();
		_0024kqd(_1);
	}

	public void _0024kqd(IEnumerable<ClientFuncEntry> _1)
	{
		foreach (ClientFuncEntry item in _1)
		{
			if (Enum.IsDefined(typeof(ClientFuncEntry), item))
			{
				_0024Cbb.SetABit((int)item);
			}
		}
	}
}
