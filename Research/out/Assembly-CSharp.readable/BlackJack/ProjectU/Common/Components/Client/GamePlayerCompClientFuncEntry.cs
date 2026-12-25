using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompClientFuncEntry(IGamePlayerCompOwner p1) : GamePlayerCompClientFuncEntryBase(p1), IGamePlayerCompClientFuncEntry, IGamePlayerCompClientFuncEntryBase, IGamePlayerComp, IGamePlayerClientFuncEntryBase, IGamePlayerClientFuncEntry
{
	private readonly BitArray _0024Vdb = new BitArray();

	public bool _0024pVd(ClientFuncEntry p1)
	{
		return _0024Vdb.IsBitSet((int)p1);
	}

	public void _0024PVd(IEnumerable<ClientFuncEntry> p1)
	{
		_0024Vdb.Clear();
		_0024qVd(p1);
	}

	public void _0024qVd(IEnumerable<ClientFuncEntry> p1)
	{
		foreach (ClientFuncEntry item in p1)
		{
			if (Enum.IsDefined(typeof(ClientFuncEntry), item))
			{
				_0024Vdb.SetABit((int)item);
			}
		}
	}
}
