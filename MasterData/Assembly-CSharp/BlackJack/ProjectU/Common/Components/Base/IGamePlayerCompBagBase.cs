using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompBagBase : IGamePlayerBagBase, IGamePlayerComp
{
	void _0024NcD(ItemType _1, int _1, int _1, GameFunctionType _1, string _1 = null);

	void _0024ocD(ItemType _1, int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);

	void _0024PcD(long _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);

	void _0024QcD(BagItem _1, GameFunctionType _1, string _1 = null);

	void _0024rcD(IEnumerable<ItemInfo> _1, GameFunctionType _1, string _1 = null);

	void _0024rcD(IEnumerable<long> _1, GameFunctionType _1, string _1 = null);

	void _0024RcD(ItemType _1, GameFunctionType _1, string _1 = null);

	bool _0024scD(BagType _1);

	bool _0024ScD(BagType _1, int _1);

	bool _0024TcD(out int _1);

	void _0024XCD(long _1, int _1);

	void _0024yCD(long _1);

	List<SoulItemInfo> _0024YCD(int _1);

	void _0024wcD(long _1, int _1);

	void _0024WcD(long _1);

	Dictionary<long, int> _0024xcD();

	bool _0024ycD(ItemType _1, int _1, int _1);

	bool _0024YcD(long _1, Predicate<InstanceBagItem> _1 = null);

	bool _0024zcD(IEnumerable<long> _1, Predicate<InstanceBagItem> _1 = null);

	void _0024bCD(BagType _1, GameFunctionType _1);

	SoulItemInfo _0024UCD(long _1, int _1);

	int _0024BCD(long _1);

	int _0024VCD(int _1, int _1, int _1);

	void _0024cCD();

	void _0024CCD();

	bool _0024cdD(IEnumerable<long> _1, bool _1, out HashSet<long> _1, out int _1);

	bool _0024ECD(long _1, bool _1, out int _1);

	bool _0024fCD(IEnumerable<long> _1, bool _1, out HashSet<long> _1, out int _1);

	long _0024FCD(int _1);

	void _0024dCD(Action<BagItem> _1, ItemType _1, int _1);

	void _0024DCD(Action<BagItem> _1, ItemType _1, int _1);

	void _0024eCD(BagItem _1);

	int _0024fdD(int _1);

	int _0024gpd();

	void _0024FdD(int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);

	int _0024gdD(int _1);

	int _0024GdD();

	void _0024hdD(int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);

	int _0024Gpd(int _1);

	int _0024HdD();

	void _0024idD(int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);

	int _0024IdD(int _1);

	int _0024jdD();

	void _0024JdD(int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);

	List<int> _0024KdD(int _1, StarCrystalSlotType _1);

	int _0024ldD(StarCrystalSlotType _1);

	int _0024LdD();

	int _0024mdD();

	int _0024MdD();

	void _0024ndD(int _1, StarCrystalSlotType _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null);
}
