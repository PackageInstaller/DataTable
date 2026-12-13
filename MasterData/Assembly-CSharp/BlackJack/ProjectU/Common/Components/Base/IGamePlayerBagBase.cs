using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerBagBase
{
	bool _0024lHD(long _1, List<long> _1, List<BagItem> _1);

	bool _0024UHD(List<long> _1, out int _1);

	bool _0024vHD(List<long> _1, out int _1);

	bool _0024XHD(long _1);

	int _0024yHD(long _1);

	int _0024whD(long _1);

	bool _0024EHD(IEnumerable<long> _1, bool _1);

	bool _0024fHD(IEnumerable<long> _1, bool _1, out int _1);

	bool _0024YHD(Rarity _1, int _1, out int _1);

	void _0024zHD(Rarity _1, int _1);

	int _0024THD(List<long> _1);

	int _0024sHD(List<long> _1);

	int _0024SHD(List<BagItem> _1);

	bool _0024ZHD(long _1, bool _1, out int _1);

	bool _0024aiD(IEnumerable<long> _1, bool _1);

	bool _0024biD(IEnumerable<long> _1, bool _1, out int _1);

	T _0024jhD<T>(ItemType _1, int _1) where T : BagItem;

	T _0024JhD<T>(long _1) where T : BagItem;

	IEnumerable<T> _0024khD<T>(ItemType _1) where T : BagItem;

	IEnumerable<T> _0024KhD<T>(ItemType _1, int _1) where T : BagItem;

	IEnumerable<T> _0024lhD<T>() where T : BagItem;

	IEnumerable<T> _0024LhD<T>(ItemFunType _1) where T : BagItem;

	bool _0024ShD(IEnumerable<ItemInfo> _1);

	bool _0024thD(ItemInfo _1);

	T _0024ThD<T>(ItemType _1, int _1) where T : BagItem;

	IEnumerable<T> _0024uhD<T>() where T : BagItem;

	bool _0024LHD(SoulItemInfo _1, out int _1);

	int _0024mHD(SoulItemInfo _1, int _1, bool _1 = false);

	bool _0024yhD(List<int> _1, out List<BagItem> _1, out long _1, out int _1);

	bool _0024RhD();

	void _0024nhD(long _1, GameFunctionType _1, string _1 = null);

	void _0024OhD(ItemInfo _1, GameFunctionType _1, string _1 = null);

	void _0024NhD(BagItem _1, GameFunctionType _1, string _1 = null, Dictionary<string, object> _1 = null);

	bool _0024QHD(long _1, int _1, out int _1);

	bool _0024rHD(long _1, out int _1);

	bool _0024RHD(List<long> _1, int _1, out int _1);

	IEnumerable<SoulRemakeWaitSelectItemInfo> _0024PHD();

	void _0024qHD();

	void _0024MHD(List<SoulRemakeWaitSelectItemInfo> _1);

	bool _0024nHD(long _1, out int _1);

	int _0024NHD();

	void _0024oHD(int _1);

	void _0024OHD(long _1, int _1);

	void _0024pHD(long _1);

	bool _0024FHD(ItemType _1, int _1, int _1);

	bool _0024gHD(ItemType _1, int _1, int _1, out int _1, out int _1);

	int _0024GHD(ItemType _1, int _1);

	bool _0024hHD(int _1, out int _1);

	void _0024HHD(int _1);

	bool _0024iHD(int _1, int _1, out int _1);

	void _0024IHD(int _1, DateTime _1, int _1);

	int _0024jHD();

	DateTime _0024JHD(int _1);

	IEnumerable<KeyValuePair<int, DateTime>> _0024kHD();

	int _0024BiD(SoulItemInfo _1, int _1);

	bool _0024YhD(int _1, bool _1, out int _1);

	void _0024miD(out List<BagItem> _1, out List<ItemInfo> _1);

	List<ItemInfo> _0024ciD(int _1, int _1, bool _1, out int _1);

	bool _0024CiD(List<long> _1, List<int> _1, bool _1, out int _1, out List<ItemInfo> _1, out int _1);

	List<SoulItemInfo> _0024MiD(int _1, List<PropertiesId> _1, bool _1, bool _1 = false);

	bool _0024zhD(int _1, int _1, out int _1);
}
