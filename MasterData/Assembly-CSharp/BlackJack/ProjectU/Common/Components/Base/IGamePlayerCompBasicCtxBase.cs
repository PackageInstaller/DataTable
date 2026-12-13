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

	void _0024CeD(int _1, GameFunctionType _1, string _1 = null);

	void _0024EeD();

	void _0024feD();

	void _0024TdD();

	void _0024peD(int _1);

	void _0024uDD(List<int> _1);

	void _0024UDD();

	Random _0024yDD();

	DateTime _0024AeD(DateTime _1);

	void _0024beD(DateTime _1);

	void _0024CED(int _1);

	void _0024neD(DateTime _1);

	void _0024NeD(DateTime _1);

	bool _0024mDD(int _1, out int _1);

	bool _0024MDD(int _1, out int _1);

	bool _0024nDD(int _1, out int _1);

	DateTime _0024NDD();

	void _0024oDD(CurrencyType _1);

	long _0024ODD(CurrencyType _1, long _1);

	long _0024pDD(CurrencyType _1, long _1);

	void _0024PDD(CurrencyType _1);

	void _0024SeD(int _1);

	void _0024teD(int _1, DateTime _1);

	void _0024cED(int _1, DateTime _1, int _1);

	void _0024TeD(Rarity _1, int _1);

	void _0024UeD(int _1);

	void _0024veD(int _1);

	void _0024xeD(DateTime _1, int _1);

	void _0024XeD(bool _1);

	bool _0024yeD(int _1, out int _1);

	void _0024YeD(int _1, int _1);

	void _0024zeD();

	void _0024jED(string _1);

	void _0024kED(int _1);
}
