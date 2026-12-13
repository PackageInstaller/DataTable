using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IBusinessCardDataContainerBase
{
	PlayerBusinessCardInfo _0024vte();

	void _0024Vte(PlayerBusinessCardInfo _1);

	void _0024wte(IList<KeyValuePair<int, DateTime>> _1);

	void _0024Wte(int _1);

	IList<KeyValuePair<int, DateTime>> _0024xte();

	IDictionary<Rarity, int> _0024Xte();

	void _0024yte(IDictionary<Rarity, int> _1);

	void _0024Yte(PlayerBusinessCardInfo _1);
}
