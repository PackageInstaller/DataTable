using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Protocol;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerOperationalActivityBase : IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer
{
	IEnumerable<ILBOperationalActivityBase> _0024vZD();

	IEnumerable<ILBOperationalActivityBase> _0024VZD(OperationalActivityType p1);

	IEnumerable<ILBOperationalActivityBase> _0024wZD(OperationalActivityType p1, ActivtyOpenLimitFlag p2);

	ILBOperationalActivityBase _0024zZD(OperationalActivityType p1, Predicate<ILBOperationalActivityBase> p2 = null);

	T _0024YZD<T>(OperationalActivityType p1) where T : class, ILBOperationalActivityBase;

	ILBOperationalActivityBase _0024WZD(OperationalActivityType p1, ActivtyOpenLimitFlag p2);

	ILBOperationalActivityBase _0024xZD(ulong p1);

	ILBOperationalActivityBase _0024XZD(int p1, Predicate<ILBOperationalActivityBase> p2 = null);

	ILBOperationalActivityBase _0024yZD(int p1, ActivtyOpenLimitFlag p2);

	bool _0024mBe(OperationalActivityType p1, out int p2, ActivtyOpenLimitFlag p3);

	bool _0024MBe(int p1, out int p2, ActivtyOpenLimitFlag p3);

	bool _0024bae(int p1, out int p2);

	void _0024Bae(bool p1);

	bool _0024cae();

	bool _0024ZZD();

	bool _0024aae();

	bool _0024Aae();

	bool _0024Cae(ulong p1, int p2, List<ProDictionary> p3, out int p4);

	bool _0024dae(ulong p1, int p2);

	bool _0024Dae(int p1, out int p2);

	bool _0024eae(out int p1);

	bool _0024Eae(int p1, out int p2);

	bool _0024fae(int p1, int p2, out int p3);

	bool _0024Fae(int p1, bool p2, DateTime p3, out int p4);

	DateTime _0024gae(int p1, DateTime p2);

	GameFunctionType _0024nBe(OperationalActivityType p1);

	bool _0024NBe(int p1, out int p2);

	bool _0024oBe(ulong p1, int p2, int p3, out int p4);

	void _0024OBe(ulong p1, int p2, int p3);

	UTuple<bool, int> _0024pBe(MultiDropFuncType p1);

	int _0024PBe(int p1);

	List<LinearGiftItem> _0024qBe(ulong p1);

	ILBOperationalActivityBase _0024ABe(int p1);

	bool _0024bBe(ulong p1, int p2, AccumulateSelectCardReceiveRewardType p3, out int p4);

	bool _0024BBe(ulong p1, out int p2);
}
