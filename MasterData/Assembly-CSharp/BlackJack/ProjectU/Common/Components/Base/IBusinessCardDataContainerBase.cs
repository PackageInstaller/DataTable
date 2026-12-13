using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IBusinessCardDataContainerBase
{
	PlayerBusinessCardInfo _0024pZe();

	void _0024PZe(PlayerBusinessCardInfo _1);

	void _0024qZe(IList<KeyValuePair<int, DateTime>> _1);

	void _0024QZe(int _1);

	IList<KeyValuePair<int, DateTime>> _0024rZe();

	IDictionary<Rarity, int> _0024RZe();

	void _0024sZe(IDictionary<Rarity, int> _1);

	void _0024SZe(PlayerBusinessCardInfo _1);
}
