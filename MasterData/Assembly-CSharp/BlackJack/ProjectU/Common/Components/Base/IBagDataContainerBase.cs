using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IBagDataContainerBase
{
	IEnumerable<T> _0024NMe<T>(ItemType _1) where T : BagItem;

	T _0024oMe<T>(ItemType _1, int _1, Predicate<T> _1 = null) where T : BagItem;

	T _0024OMe<T>(long _1) where T : BagItem;

	IEnumerable<T> _0024pMe<T>() where T : BagItem;

	void _0024PMe(ItemType _1, int _1, int _1);

	void _0024qMe(BagItem _1);

	void _0024QMe(long _1, int _1);

	void _0024rMe(long _1, int _1);

	void _0024RMe(long _1);

	Dictionary<long, int> _0024sMe();

	void _0024SMe();

	void _0024tMe(long _1, int _1);

	void _0024TMe(long _1);

	Dictionary<long, int> _0024uMe();

	void _0024UMe();

	void _0024vMe(long _1, bool _1);

	void _0024VMe(BagItem _1);

	int _0024wMe();

	void _0024WMe(long _1, bool _1);

	void _0024xMe(List<SoulRemakeWaitSelectItemInfo> _1);

	IEnumerable<SoulRemakeWaitSelectItemInfo> _0024XMe();

	void _0024yMe();

	void _0024YMe(long _1, int _1);

	int _0024zMe();

	void _0024ZMe(long _1);

	void _0024ane(int _1);

	int _0024Ane();

	DateTime _0024bne(int _1);

	IEnumerable<KeyValuePair<int, DateTime>> _0024Bne();

	void _0024cne(int _1, DateTime _1);

	int _0024Cne();

	void _0024dne(int _1, bool _1);

	IEnumerable<int> _0024Dne();

	bool _0024ene(int _1);
}
