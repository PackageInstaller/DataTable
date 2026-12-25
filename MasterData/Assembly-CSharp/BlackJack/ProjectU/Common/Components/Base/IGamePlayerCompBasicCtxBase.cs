using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompBasicCtxBase : IGamePlayerBasicCtxBase, IGamePlayerComp
{
	event Action<int> EventOnPlayerLevelUp;

	event Action<int, int> EventOnPlayerLevelChange;

	event Action<CurrencyType, long> EventOnCurrencyChange;

	event Action EventOnDailyRefresh;

	event Action EventOnWeekRefresh;

	void _0024dkD(int p1, GameFunctionType p2, string p3 = null);

	void _0024fkD();

	void _0024FkD();

	void _0024ujD();

	void _0024PkD(int p1);

	void _0024UJD(List<int> p1);

	void _0024vJD();

	Random _0024YJD();

	DateTime _0024bkD(DateTime p1);

	void _0024BkD(DateTime p1);

	void _0024dKD(int p1);

	void _0024NkD(DateTime p1);

	void _0024okD(DateTime p1);

	bool _0024MJD(int p1, out int p2);

	bool _0024nJD(int p1, out int p2);

	bool _0024NJD(int p1, out int p2);

	DateTime _0024oJD();

	void _0024OJD(CurrencyType p1);

	long _0024pJD(CurrencyType p1, long p2);

	long _0024PJD(CurrencyType p1, long p2);

	void _0024qJD(CurrencyType p1);

	void _0024tkD(int p1);

	void _0024TkD(int p1, DateTime p2);

	void _0024CKD(int p1, DateTime p2, int p3);

	void _0024ukD(Rarity p1, int p2);

	void _0024vkD(int p1);

	void _0024VkD(int p1);

	void _0024XkD(DateTime p1, int p2);

	void _0024ykD(bool p1);

	bool _0024YkD(int p1, out int p2);

	void _0024zkD(int p1, int p2);

	void _0024ZkD();

	void _0024JKD(string p1);

	void _0024KKD(int p1);
}
