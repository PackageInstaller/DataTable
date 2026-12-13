using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompBagBase : IGamePlayerBagBase, IGamePlayerComp
{
	void _0024mhD(ItemType _1, int _1, int _1, GameFunctionType _1, string _1 = null);

	void _0024MhD(ItemType _1, int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);

	void _0024ohD(long _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);

	void _0024phD(BagItem _1, GameFunctionType _1, string _1 = null);

	void _0024PhD(IEnumerable<ItemInfo> _1, GameFunctionType _1, string _1 = null);

	void _0024PhD(IEnumerable<long> _1, GameFunctionType _1, string _1 = null);

	void _0024qhD(ItemType _1, GameFunctionType _1, string _1 = null);

	bool _0024QhD(BagType _1);

	bool _0024rhD(BagType _1, int _1);

	bool _0024shD(out int _1);

	void _0024wHD(long _1, int _1);

	void _0024WHD(long _1);

	List<SoulItemInfo> _0024xHD(int _1);

	void _0024UhD(long _1, int _1);

	void _0024vhD(long _1);

	Dictionary<long, int> _0024VhD();

	bool _0024WhD(ItemType _1, int _1, int _1);

	bool _0024xhD(long _1, Predicate<InstanceBagItem> _1 = null);

	bool _0024XhD(IEnumerable<long> _1, Predicate<InstanceBagItem> _1 = null);

	void _0024ZhD(BagType _1, GameFunctionType _1);

	SoulItemInfo _0024tHD(long _1, int _1);

	int _0024aHD(long _1);

	int _0024uHD(int _1, int _1, int _1);

	void _0024AHD();

	void _0024bHD();

	bool _0024AiD(IEnumerable<long> _1, bool _1, out HashSet<long> _1, out int _1);

	bool _0024dHD(long _1, bool _1, out int _1);

	bool _0024DHD(IEnumerable<long> _1, bool _1, out HashSet<long> _1, out int _1);

	long _0024eHD(int _1);

	void _0024BHD(Action<BagItem> _1, ItemType _1, int _1);

	void _0024cHD(Action<BagItem> _1, ItemType _1, int _1);

	void _0024CHD(BagItem _1);

	int _0024DiD(int _1);

	int _0024kTd();

	void _0024eiD(int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);

	int _0024EiD(int _1);

	int _0024fiD();

	void _0024FiD(int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);

	int _0024KTd(int _1);

	int _0024giD();

	void _0024GiD(int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);

	int _0024hiD(int _1);

	int _0024HiD();

	void _0024iiD(int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);

	List<int> _0024jiD(int _1, StarCrystalSlotType _1);

	int _0024JiD(StarCrystalSlotType _1);

	int _0024kiD();

	int _0024KiD();

	int _0024liD();

	void _0024LiD(int _1, StarCrystalSlotType _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);
}
