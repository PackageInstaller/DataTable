using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Protocol;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerOperationalActivityBase : IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer
{
	IEnumerable<ILBOperationalActivityBase> _0024tYD();

	IEnumerable<ILBOperationalActivityBase> _0024TYD(OperationalActivityType _1);

	IEnumerable<ILBOperationalActivityBase> _0024uYD(OperationalActivityType _1, ActivtyOpenLimitFlag _1);

	ILBOperationalActivityBase _0024xYD(OperationalActivityType _1, Predicate<ILBOperationalActivityBase> _1 = null);

	T _0024WYD<T>(OperationalActivityType _1) where T : class, ILBOperationalActivityBase;

	ILBOperationalActivityBase _0024UYD(OperationalActivityType _1, ActivtyOpenLimitFlag _1);

	ILBOperationalActivityBase _0024vYD(ulong _1);

	ILBOperationalActivityBase _0024VYD(int _1, Predicate<ILBOperationalActivityBase> _1 = null);

	ILBOperationalActivityBase _0024wYD(int _1, ActivtyOpenLimitFlag _1);

	bool _0024kAe(OperationalActivityType _1, out int _1, ActivtyOpenLimitFlag _1);

	bool _0024KAe(int _1, out int _1, ActivtyOpenLimitFlag _1);

	bool _0024zYD(int _1, out int _1);

	void _0024ZYD(bool _1);

	bool _0024azD();

	bool _0024XYD();

	bool _0024yYD();

	bool _0024YYD();

	bool _0024AzD(ulong _1, int _1, List<ProDictionary> _1, out int _1);

	bool _0024bzD(ulong _1, int _1);

	bool _0024BzD(int _1, out int _1);

	bool _0024czD(out int _1);

	bool _0024CzD(int _1, out int _1);

	bool _0024dzD(int _1, int _1, out int _1);

	bool _0024DzD(int _1, bool _1, DateTime _1, out int _1);

	DateTime _0024ezD(int _1, DateTime _1);

	GameFunctionType _0024lAe(OperationalActivityType _1);

	bool _0024LAe(int _1, out int _1);

	bool _0024mAe(ulong _1, int _1, int _1, out int _1);

	void _0024MAe(ulong _1, int _1, int _1);

	UTuple<bool, int> _0024nAe(MultiDropFuncType _1);

	int _0024NAe(int _1);

	List<LinearGiftItem> _0024oAe(ulong _1);

	ILBOperationalActivityBase _0024Yae(int _1);

	bool _0024zae(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1, out int _1);

	bool _0024Zae(ulong _1, out int _1);
}
