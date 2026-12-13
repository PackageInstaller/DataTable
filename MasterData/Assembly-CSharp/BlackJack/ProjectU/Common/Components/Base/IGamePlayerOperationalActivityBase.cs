using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Protocol;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerOperationalActivityBase : IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer
{
	IEnumerable<ILBOperationalActivityBase> _0024BTD();

	IEnumerable<ILBOperationalActivityBase> _0024cTD(OperationalActivityType _1);

	IEnumerable<ILBOperationalActivityBase> _0024CTD(OperationalActivityType _1, ActivtyOpenLimitFlag _1);

	ILBOperationalActivityBase _0024FTD(OperationalActivityType _1, Predicate<ILBOperationalActivityBase> _1 = null);

	T _0024fTD<T>(OperationalActivityType _1) where T : class, ILBOperationalActivityBase;

	ILBOperationalActivityBase _0024dTD(OperationalActivityType _1, ActivtyOpenLimitFlag _1);

	ILBOperationalActivityBase _0024DTD(ulong _1);

	ILBOperationalActivityBase _0024eTD(int _1, Predicate<ILBOperationalActivityBase> _1 = null);

	ILBOperationalActivityBase _0024ETD(int _1, ActivtyOpenLimitFlag _1);

	bool _0024SvD(OperationalActivityType _1, out int _1, ActivtyOpenLimitFlag _1);

	bool _0024tvD(int _1, out int _1, ActivtyOpenLimitFlag _1);

	bool _0024HTD(int _1, out int _1);

	void _0024iTD(bool _1);

	bool _0024ITD();

	bool _0024gTD();

	bool _0024GTD();

	bool _0024hTD();

	bool _0024jTD(ulong _1, int _1, List<ProDictionary> _1, out int _1);

	bool _0024JTD(ulong _1, int _1);

	bool _0024kTD(int _1, out int _1);

	bool _0024KTD(out int _1);

	bool _0024lTD(int _1, out int _1);

	bool _0024LTD(int _1, int _1, out int _1);

	bool _0024mTD(int _1, bool _1, DateTime _1, out int _1);

	DateTime _0024MTD(int _1, DateTime _1);

	GameFunctionType _0024TvD(OperationalActivityType _1);

	bool _0024uvD(int _1, out int _1);

	bool _0024UvD(ulong _1, int _1, int _1, out int _1);

	void _0024vvD(ulong _1, int _1, int _1);

	UTuple<bool, int> _0024VvD(MultiDropFuncType _1);

	int _0024wvD(int _1);

	List<LinearGiftItem> _0024WvD(ulong _1);

	ILBOperationalActivityBase _0024hvD(int _1);

	bool _0024HvD(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1, out int _1);

	bool _0024ivD(ulong _1, out int _1);
}
