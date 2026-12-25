using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerBagBase
{
	bool _0024nID(long p1, List<long> p2, List<BagItem> p3);

	bool _0024WID(List<long> p1, out int p2);

	bool _0024xID(List<long> p1, out int p2);

	bool _0024ZID(long p1);

	int _0024ajD(long p1);

	int _0024yiD(long p1);

	bool _0024GID(IEnumerable<long> p1, bool p2);

	bool _0024hID(IEnumerable<long> p1, bool p2, out int p3);

	bool _0024AjD(Rarity p1, int p2, out int p3);

	void _0024bjD(Rarity p1, int p2);

	int _0024VID(List<long> p1);

	int _0024uID(List<long> p1);

	int _0024UID(List<BagItem> p1);

	bool _0024BjD(long p1, bool p2, out int p3);

	bool _0024cjD(IEnumerable<long> p1, bool p2);

	bool _0024djD(IEnumerable<long> p1, bool p2, out int p3);

	T _0024liD<T>(ItemType p1, int p2) where T : BagItem;

	T _0024LiD<T>(long p1) where T : BagItem;

	IEnumerable<T> _0024miD<T>(ItemType p1) where T : BagItem;

	IEnumerable<T> _0024MiD<T>(ItemType p1, int p2) where T : BagItem;

	IEnumerable<T> _0024niD<T>() where T : BagItem;

	IEnumerable<T> _0024NiD<T>(ItemFunType p1) where T : BagItem;

	bool _0024UiD(IEnumerable<ItemInfo> p1);

	bool _0024viD(ItemInfo p1);

	T _0024ViD<T>(ItemType p1, int p2) where T : BagItem;

	IEnumerable<T> _0024wiD<T>() where T : BagItem;

	bool _0024NID(SoulItemInfo p1, out int p2);

	int _0024oID(SoulItemInfo p1, int p2, bool p3 = false);

	bool _0024aID(List<int> p1, out List<BagItem> p2, out long p3, out int p4);

	bool _0024TiD();

	void _0024piD(long p1, GameFunctionType p2, string p3 = null);

	void _0024QiD(ItemInfo p1, GameFunctionType p2, string p3 = null);

	void _0024PiD(BagItem p1, GameFunctionType p2, string p3 = null, Dictionary<string, object> p4 = null);

	bool _0024SID(long p1, int p2, out int p3);

	bool _0024tID(long p1, out int p2);

	bool _0024TID(List<long> p1, int p2, out int p3);

	IEnumerable<SoulRemakeWaitSelectItemInfo> _0024RID();

	void _0024sID();

	void _0024OID(List<SoulRemakeWaitSelectItemInfo> p1);

	bool _0024pID(long p1, out int p2);

	int _0024PID();

	void _0024qID(int p1);

	void _0024QID(long p1, int p2);

	void _0024rID(long p1);

	bool _0024HID(ItemType p1, int p2, int p3);

	bool _0024iID(ItemType p1, int p2, int p3, out int p4, out int p5);

	int _0024IID(ItemType p1, int p2);

	bool _0024jID(int p1, out int p2);

	void _0024JID(int p1);

	bool _0024kID(int p1, int p2, out int p3);

	void _0024KID(int p1, DateTime p2, int p3);

	int _0024lID();

	DateTime _0024LID(int p1);

	IEnumerable<KeyValuePair<int, DateTime>> _0024mID();

	int _0024DjD(SoulItemInfo p1, int p2);

	bool _0024AID(int p1, bool p2, out int p3);

	void _0024ojD(out List<BagItem> p1, out List<ItemInfo> p2);

	List<ItemInfo> _0024ejD(int p1, int p2, bool p3, out int p4);

	bool _0024EjD(List<long> p1, List<int> p2, bool p3, out int p4, out List<ItemInfo> p5, out int p6);

	List<SoulItemInfo> _0024OjD(int p1, List<PropertiesId> p2, bool p3, bool p4 = false);

	bool _0024bID(int p1, int p2, out int p3);
}
