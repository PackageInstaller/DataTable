using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IBagDataContainerBase
{
	IEnumerable<T> _0024Hte<T>(ItemType _1) where T : BagItem;

	T _0024ite<T>(ItemType _1, int _1, Predicate<T> _1 = null) where T : BagItem;

	T _0024Ite<T>(long _1) where T : BagItem;

	IEnumerable<T> _0024jte<T>() where T : BagItem;

	void _0024Jte(ItemType _1, int _1, int _1);

	void _0024kte(BagItem _1);

	void _0024Kte(long _1, int _1);

	void _0024lte(long _1, int _1);

	void _0024Lte(long _1);

	Dictionary<long, int> _0024mte();

	void _0024Mte();

	void _0024nte(long _1, int _1);

	void _0024Nte(long _1);

	Dictionary<long, int> _0024ote();

	void _0024Ote();

	void _0024pte(long _1, bool _1);

	void _0024Pte(BagItem _1);

	int _0024qte();

	void _0024Qte(long _1, bool _1);

	void _0024rte(List<SoulRemakeWaitSelectItemInfo> _1);

	IEnumerable<SoulRemakeWaitSelectItemInfo> _0024Rte();

	void _0024ste();

	void _0024Ste(long _1, int _1);

	int _0024tte();

	void _0024Tte(long _1);

	void _0024ute(int _1);

	int _0024Ute();

	DateTime _0024vte(int _1);

	IEnumerable<KeyValuePair<int, DateTime>> _0024Vte();

	void _0024wte(int _1, DateTime _1);

	int _0024Wte();

	void _0024xte(int _1, bool _1);

	IEnumerable<int> _0024Xte();

	bool _0024yte(int _1);
}
