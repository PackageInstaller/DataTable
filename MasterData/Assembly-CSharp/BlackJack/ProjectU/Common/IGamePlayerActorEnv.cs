using System;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerActorEnv
{
	void _0024ENd(IGameEventPipeListener _1);

	void _0024fNd(IGameEventPipeListener _1);

	void _0024FNd(GameEvent _1);

	int _0024gNd();

	long _0024GNd(int _1, CharStatisticalDataType _1);

	long _0024hNd(int _1, CharStatisticalDataType _1, int _1);

	long _0024HNd(StatisticalDataType _1);

	long _0024iNd(StatisticalDataType _1, int _1);

	void _0024INd(StatisticalDataType _1, long _1);

	void _0024jNd(StatisticalDataType _1, int _1, long _1);

	void _0024JNd(int _1, CharStatisticalDataType _1, long _1);

	void _0024kNd(int _1, CharStatisticalDataType _1, int _1, long _1);

	void _0024KNd(int _1);

	void _0024lNd(Action<int> _1);

	IOperateLog _0024LNd();

	string _0024mNd();

	bool _0024MNd(int _1, int _1);

	void _0024nNd(string _1, params object[] _1);

	void _0024NNd(string _1, params object[] _1);

	void _0024oNd(string _1, params object[] _1);
}
