using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBag : IGamePlayerBagBase
{
	IEnumerable<T> _0024kOd<T>(BagType _1) where T : BagItem;

	IEnumerable<T> _0024KOd<T>(BagType _1) where T : BagItem;

	IEnumerable<T> _0024lOd<T>(ItemFunType _1) where T : BagItem;

	void _0024LOd(IEnumerable<BagItem> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "", bool _1 = false);

	void _0024mOd(IEnumerable<BagItem> _1, IEnumerable<AddCurrencyRule> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "");

	int _0024MOd(int _1, ItemType _1);

	int _0024nOd(ItemType _1, int _1);

	IEnumerable<T> _0024NOd<T>(ItemType _1) where T : BagItem;

	IEnumerable<T> _0024oOd<T>(ItemType _1) where T : BagItem;

	IEnumerable<T> _0024OOd<T>(ItemType _1, int _1) where T : BagItem;

	IEnumerable<int> _0024pOd();

	long _0024POd(List<int> _1);

	void _0024qOd(SoulItemInfo _1, List<long> _1, List<BagItem> _1);

	Fix64 _0024QOd(long _1);

	void _0024rOd(List<long> _1, BagItem _1);

	void _0024ROd(long _1);

	void _0024sOd(long _1, bool _1);

	int _0024SOd(SoulItemInfo _1, int _1);

	void _0024tOd(int _1, IEnumerable<long> _1);

	IEnumerable<int> _0024TOd();

	int _0024uOd(BagType _1);

	int _0024gpd();

	int _0024Gpd(int _1);

	void _0024UOd(int _1, bool _1);

	void _0024vOd(List<BagItem> _1, List<BagItem> _1);

	void _0024VOd(List<long> _1, List<ItemInfo> _1, BagItem _1, int _1);

	IEnumerable<int> _0024wOd();

	void _0024WOd(int _1, int _1, long _1);
}
