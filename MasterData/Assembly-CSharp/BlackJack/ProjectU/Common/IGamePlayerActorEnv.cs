using System;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerActorEnv
{
	void _0024GOd(IGameEventPipeListener p1);

	void _0024hOd(IGameEventPipeListener p1);

	void _0024HOd(GameEvent p1);

	int _0024iOd();

	long _0024IOd(int p1, CharStatisticalDataType p2);

	long _0024jOd(int p1, CharStatisticalDataType p2, int p3);

	long _0024JOd(StatisticalDataType p1);

	long _0024kOd(StatisticalDataType p1, int p2);

	void _0024KOd(StatisticalDataType p1, long p2);

	void _0024lOd(StatisticalDataType p1, int p2, long p3);

	void _0024LOd(int p1, CharStatisticalDataType p2, long p3);

	void _0024mOd(int p1, CharStatisticalDataType p2, int p3, long p4);

	void _0024MOd(int p1);

	void _0024nOd(Action<int> p1);

	IOperateLog _0024NOd();

	string _0024oOd();

	bool _0024OOd(int p1, int p2);

	void _0024pOd(string p1, params object[] p2);

	void _0024POd(string p1, params object[] p2);

	void _0024qOd(string p1, params object[] p2);
}
