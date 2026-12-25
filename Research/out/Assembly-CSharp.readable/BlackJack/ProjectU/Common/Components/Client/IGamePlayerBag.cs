using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBag : IGamePlayerBagBase
{
	IEnumerable<T> _0024qud<T>(BagType p1) where T : BagItem;

	IEnumerable<T> _0024Qud<T>(BagType p1) where T : BagItem;

	IEnumerable<T> _0024rud<T>(ItemFunType p1) where T : BagItem;

	void _0024Rud(IEnumerable<BagItem> p1, GameFunctionType p2 = GameFunctionType.GameFunctionType_None, string p3 = "", bool p4 = false);

	void _0024sud(IEnumerable<BagItem> p1, IEnumerable<AddCurrencyRule> p2, GameFunctionType p3 = GameFunctionType.GameFunctionType_None, string p4 = "");

	int _0024Sud(int p1, ItemType p2);

	int _0024tud(ItemType p1, int p2);

	IEnumerable<T> _0024Tud<T>(ItemType p1) where T : BagItem;

	IEnumerable<T> _0024uud<T>(ItemType p1) where T : BagItem;

	IEnumerable<T> _0024Uud<T>(ItemType p1, int p2) where T : BagItem;

	IEnumerable<int> _0024vud();

	long _0024Vud(List<int> p1);

	void _0024wud(SoulItemInfo p1, List<long> p2, List<BagItem> p3);

	Fix64 _0024Wud(long p1);

	void _0024xud(List<long> p1, BagItem p2);

	void _0024Xud(long p1);

	void _0024yud(long p1, bool p2);

	int _0024Yud(SoulItemInfo p1, int p2);

	void _0024zud(int p1, IEnumerable<long> p2);

	IEnumerable<int> _0024Zud();

	int _0024aUd(BagType p1);

	int _0024mUd();

	int _0024MUd(int p1);

	void _0024AUd(int p1, bool p2);

	void _0024bUd(List<BagItem> p1, List<BagItem> p2);

	void _0024BUd(List<long> p1, List<ItemInfo> p2, BagItem p3, int p4);

	IEnumerable<int> _0024cUd();

	void _0024CUd(int p1, int p2, long p3);
}
