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

	void _0024bjD(int _1, GameFunctionType _1, string _1 = null);

	void _0024djD();

	void _0024DjD();

	void _0024siD();

	void _0024NjD(int _1);

	void _0024SID(List<int> _1);

	void _0024tID();

	Random _0024WID();

	DateTime _0024zID(DateTime _1);

	void _0024ZID(DateTime _1);

	void _0024bJD(int _1);

	void _0024LjD(DateTime _1);

	void _0024mjD(DateTime _1);

	bool _0024KID(int _1, out int _1);

	bool _0024lID(int _1, out int _1);

	bool _0024LID(int _1, out int _1);

	DateTime _0024mID();

	void _0024MID(CurrencyType _1);

	long _0024nID(CurrencyType _1, long _1);

	long _0024NID(CurrencyType _1, long _1);

	void _0024oID(CurrencyType _1);

	void _0024rjD(int _1);

	void _0024RjD(int _1, DateTime _1);

	void _0024AJD(int _1, DateTime _1, int _1);

	void _0024sjD(Rarity _1, int _1);

	void _0024tjD(int _1);

	void _0024TjD(int _1);

	void _0024VjD(DateTime _1, int _1);

	void _0024wjD(bool _1);

	bool _0024WjD(int _1, out int _1);

	void _0024xjD(int _1, int _1);

	void _0024XjD();

	void _0024HJD(string _1);

	void _0024IJD(int _1);
}
