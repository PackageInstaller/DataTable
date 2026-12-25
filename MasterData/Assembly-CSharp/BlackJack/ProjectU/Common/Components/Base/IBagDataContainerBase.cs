using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IBagDataContainerBase
{
	IEnumerable<T> _0024Wue<T>(ItemType p1) where T : BagItem;

	T _0024xue<T>(ItemType p1, int p2, Predicate<T> p3 = null) where T : BagItem;

	T _0024Xue<T>(long p1) where T : BagItem;

	IEnumerable<T> _0024yue<T>() where T : BagItem;

	void _0024Yue(ItemType p1, int p2, int p3);

	void _0024zue(BagItem p1);

	void _0024Zue(long p1, int p2);

	void _0024aUe(long p1, int p2);

	void _0024AUe(long p1);

	Dictionary<long, int> _0024bUe();

	void _0024BUe();

	void _0024cUe(long p1, int p2);

	void _0024CUe(long p1);

	Dictionary<long, int> _0024dUe();

	void _0024DUe();

	void _0024eUe(long p1, bool p2);

	void _0024EUe(BagItem p1);

	int _0024fUe();

	void _0024FUe(long p1, bool p2);

	void _0024gUe(List<SoulRemakeWaitSelectItemInfo> p1);

	IEnumerable<SoulRemakeWaitSelectItemInfo> _0024GUe();

	void _0024hUe();

	void _0024HUe(long p1, int p2);

	int _0024iUe();

	void _0024IUe(long p1);

	void _0024jUe(int p1);

	int _0024JUe();

	DateTime _0024kUe(int p1);

	IEnumerable<KeyValuePair<int, DateTime>> _0024KUe();

	void _0024lUe(int p1, DateTime p2);

	int _0024LUe();

	void _0024mUe(int p1, bool p2);

	IEnumerable<int> _0024MUe();

	bool _0024nUe(int p1);
}
