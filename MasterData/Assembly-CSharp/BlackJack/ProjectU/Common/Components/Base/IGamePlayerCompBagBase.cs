using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompBagBase : IGamePlayerBagBase, IGamePlayerComp
{
	void _0024oiD(ItemType p1, int p2, int p3, GameFunctionType p4, string p5 = null);

	void _0024OiD(ItemType p1, int p2, int p3, GameFunctionType p4, string p5 = null, string p6 = null);

	void _0024qiD(long p1, int p2, GameFunctionType p3, string p4 = null, string p5 = null);

	void _0024riD(BagItem p1, GameFunctionType p2, string p3 = null);

	void _0024RiD(IEnumerable<ItemInfo> p1, GameFunctionType p2, string p3 = null);

	void _0024RiD(IEnumerable<long> p1, GameFunctionType p2, string p3 = null);

	void _0024siD(ItemType p1, GameFunctionType p2, string p3 = null);

	bool _0024SiD(BagType p1);

	bool _0024tiD(BagType p1, int p2);

	bool _0024uiD(out int p1);

	void _0024yID(long p1, int p2);

	void _0024YID(long p1);

	List<SoulItemInfo> _0024zID(int p1);

	void _0024WiD(long p1, int p2);

	void _0024xiD(long p1);

	Dictionary<long, int> _0024XiD();

	bool _0024YiD(ItemType p1, int p2, int p3);

	bool _0024ziD(long p1, Predicate<InstanceBagItem> p2 = null);

	bool _0024ZiD(IEnumerable<long> p1, Predicate<InstanceBagItem> p2 = null);

	void _0024BID(BagType p1, GameFunctionType p2);

	SoulItemInfo _0024vID(long p1, int p2);

	int _0024cID(long p1);

	int _0024wID(int p1, int p2, int p3);

	void _0024CID();

	void _0024dID();

	bool _0024CjD(IEnumerable<long> p1, bool p2, out HashSet<long> p3, out int p4);

	bool _0024fID(long p1, bool p2, out int p3);

	bool _0024FID(IEnumerable<long> p1, bool p2, out HashSet<long> p3, out int p4);

	long _0024gID(int p1);

	void _0024DID(Action<BagItem> p1, ItemType p2, int p3);

	void _0024eID(Action<BagItem> p1, ItemType p2, int p3);

	void _0024EID(BagItem p1);

	int _0024FjD(int p1);

	int _0024mUd();

	void _0024gjD(int p1, int p2, GameFunctionType p3, string p4 = null, string p5 = null);

	int _0024GjD(int p1);

	int _0024hjD();

	void _0024HjD(int p1, int p2, GameFunctionType p3, string p4 = null, string p5 = null);

	int _0024MUd(int p1);

	int _0024ijD();

	void _0024IjD(int p1, int p2, GameFunctionType p3, string p4 = null, string p5 = null);

	int _0024jjD(int p1);

	int _0024JjD();

	void _0024kjD(int p1, int p2, GameFunctionType p3, string p4 = null, string p5 = null);

	List<int> _0024ljD(int p1, StarCrystalSlotType p2);

	int _0024LjD(StarCrystalSlotType p1);

	int _0024mjD();

	int _0024MjD();

	int _0024njD();

	void _0024NjD(int p1, StarCrystalSlotType p2, int p3, GameFunctionType p4, string p5 = null, string p6 = null);
}
