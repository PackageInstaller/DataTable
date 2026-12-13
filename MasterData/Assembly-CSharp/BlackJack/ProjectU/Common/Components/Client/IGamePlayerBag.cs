using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBag : IGamePlayerBagBase
{
	IEnumerable<T> _0024otd<T>(BagType _1) where T : BagItem;

	IEnumerable<T> _0024Otd<T>(BagType _1) where T : BagItem;

	IEnumerable<T> _0024ptd<T>(ItemFunType _1) where T : BagItem;

	void _0024Ptd(IEnumerable<BagItem> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "", bool _1 = false);

	void _0024qtd(IEnumerable<BagItem> _1, IEnumerable<AddCurrencyRule> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "");

	int _0024Qtd(int _1, ItemType _1);

	int _0024rtd(ItemType _1, int _1);

	IEnumerable<T> _0024Rtd<T>(ItemType _1) where T : BagItem;

	IEnumerable<T> _0024std<T>(ItemType _1) where T : BagItem;

	IEnumerable<T> _0024Std<T>(ItemType _1, int _1) where T : BagItem;

	IEnumerable<int> _0024ttd();

	long _0024Ttd(List<int> _1);

	void _0024utd(SoulItemInfo _1, List<long> _1, List<BagItem> _1);

	Fix64 _0024Utd(long _1);

	void _0024vtd(List<long> _1, BagItem _1);

	void _0024Vtd(long _1);

	void _0024wtd(long _1, bool _1);

	int _0024Wtd(SoulItemInfo _1, int _1);

	void _0024xtd(int _1, IEnumerable<long> _1);

	IEnumerable<int> _0024Xtd();

	int _0024ytd(BagType _1);

	int _0024kTd();

	int _0024KTd(int _1);

	void _0024Ytd(int _1, bool _1);

	void _0024ztd(List<BagItem> _1, List<BagItem> _1);

	void _0024Ztd(List<long> _1, List<ItemInfo> _1, BagItem _1, int _1);

	IEnumerable<int> _0024aTd();

	void _0024ATd(int _1, int _1, long _1);
}
