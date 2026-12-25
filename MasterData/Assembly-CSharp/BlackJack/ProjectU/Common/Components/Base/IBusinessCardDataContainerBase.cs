using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IBusinessCardDataContainerBase
{
	PlayerBusinessCardInfo _0024ebE();

	void _0024EbE(PlayerBusinessCardInfo p1);

	void _0024fbE(IList<KeyValuePair<int, DateTime>> p1);

	void _0024FbE(int p1);

	IList<KeyValuePair<int, DateTime>> _0024gbE();

	IDictionary<Rarity, int> _0024GbE();

	void _0024hbE(IDictionary<Rarity, int> p1);

	void _0024HbE(PlayerBusinessCardInfo p1);
}
