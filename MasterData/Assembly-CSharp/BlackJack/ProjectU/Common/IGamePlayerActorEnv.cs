using System;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerActorEnv
{
	void _0024Bjd(IGameEventPipeListener _1);

	void _0024cjd(IGameEventPipeListener _1);

	void _0024Cjd(GameEvent _1);

	int _0024djd();

	long _0024Djd(int _1, CharStatisticalDataType _1);

	long _0024ejd(int _1, CharStatisticalDataType _1, int _1);

	long _0024Ejd(StatisticalDataType _1);

	long _0024fjd(StatisticalDataType _1, int _1);

	void _0024Fjd(StatisticalDataType _1, long _1);

	void _0024gjd(StatisticalDataType _1, int _1, long _1);

	void _0024Gjd(int _1, CharStatisticalDataType _1, long _1);

	void _0024hjd(int _1, CharStatisticalDataType _1, int _1, long _1);

	void _0024Hjd(int _1);

	void _0024ijd(Action<int> _1);

	IOperateLog _0024Ijd();

	string _0024jjd();

	bool _0024Jjd(int _1, int _1);

	void _0024kjd(string _1, params object[] _1);

	void _0024Kjd(string _1, params object[] _1);

	void _0024ljd(string _1, params object[] _1);
}
