using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerBagBase
{
	bool _0024MCD(long _1, List<long> _1, List<BagItem> _1);

	bool _0024wCD(List<long> _1, out int _1);

	bool _0024WCD(List<long> _1, out int _1);

	bool _0024zCD(long _1);

	int _0024ZCD(long _1);

	int _0024XcD(long _1);

	bool _0024gCD(IEnumerable<long> _1, bool _1);

	bool _0024GCD(IEnumerable<long> _1, bool _1, out int _1);

	bool _0024adD(Rarity _1, int _1, out int _1);

	void _0024AdD(Rarity _1, int _1);

	int _0024vCD(List<long> _1);

	int _0024TCD(List<long> _1);

	int _0024uCD(List<BagItem> _1);

	bool _0024bdD(long _1, bool _1, out int _1);

	bool _0024BdD(IEnumerable<long> _1, bool _1);

	bool _0024CdD(IEnumerable<long> _1, bool _1, out int _1);

	T _0024KcD<T>(ItemType _1, int _1) where T : BagItem;

	T _0024lcD<T>(long _1) where T : BagItem;

	IEnumerable<T> _0024LcD<T>(ItemType _1) where T : BagItem;

	IEnumerable<T> _0024mcD<T>(ItemType _1, int _1) where T : BagItem;

	IEnumerable<T> _0024McD<T>() where T : BagItem;

	IEnumerable<T> _0024ncD<T>(ItemFunType _1) where T : BagItem;

	bool _0024ucD(IEnumerable<ItemInfo> _1);

	bool _0024UcD(ItemInfo _1);

	T _0024vcD<T>(ItemType _1, int _1) where T : BagItem;

	IEnumerable<T> _0024VcD<T>() where T : BagItem;

	bool _0024nCD(SoulItemInfo _1, out int _1);

	int _0024NCD(SoulItemInfo _1, int _1, bool _1 = false);

	bool _0024ZcD(List<int> _1, out List<BagItem> _1, out long _1, out int _1);

	bool _0024tcD();

	void _0024OcD(long _1, GameFunctionType _1, string _1 = null);

	void _0024qcD(ItemInfo _1, GameFunctionType _1, string _1 = null);

	void _0024pcD(BagItem _1, GameFunctionType _1, string _1 = null, Dictionary<string, object> _1 = null);

	bool _0024sCD(long _1, int _1, out int _1);

	bool _0024SCD(long _1, out int _1);

	bool _0024tCD(List<long> _1, int _1, out int _1);

	IEnumerable<SoulRemakeWaitSelectItemInfo> _0024rCD();

	void _0024RCD();

	void _0024oCD(List<SoulRemakeWaitSelectItemInfo> _1);

	bool _0024OCD(long _1, out int _1);

	int _0024pCD();

	void _0024PCD(int _1);

	void _0024qCD(long _1, int _1);

	void _0024QCD(long _1);

	bool _0024hCD(ItemType _1, int _1, int _1);

	bool _0024HCD(ItemType _1, int _1, int _1, out int _1, out int _1);

	int _0024iCD(ItemType _1, int _1);

	bool _0024ICD(int _1, out int _1);

	void _0024jCD(int _1);

	bool _0024JCD(int _1, int _1, out int _1);

	void _0024kCD(int _1, DateTime _1, int _1);

	int _0024KCD();

	DateTime _0024lCD(int _1);

	IEnumerable<KeyValuePair<int, DateTime>> _0024LCD();

	int _0024ddD(SoulItemInfo _1, int _1);

	bool _0024aCD(int _1, bool _1, out int _1);

	void _0024NdD(out List<BagItem> _1, out List<ItemInfo> _1);

	List<ItemInfo> _0024DdD(int _1, int _1, bool _1, out int _1);

	bool _0024edD(List<long> _1, List<int> _1, bool _1, out int _1, out List<ItemInfo> _1, out int _1);

	List<SoulItemInfo> _0024odD(int _1, List<PropertiesId> _1, bool _1, bool _1 = false);

	bool _0024ACD(int _1, int _1, out int _1);
}
