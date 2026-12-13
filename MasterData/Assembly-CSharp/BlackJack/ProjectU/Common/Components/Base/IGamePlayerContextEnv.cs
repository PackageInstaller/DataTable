using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerContextEnv
{
	void Flush();

	void FlushRankList();

	IOperateLog GetOperateLog();

	int GetBornChannelId();

	int GetBornChannelIdFromUserId(string _1);

	int GetCurrChannelIdFromUserId(string _1);

	string GetGuildName();

	BattleBase GetBattleFromContextByGM();

	void LogDebug(string _1);

	void LogDebugFormatEx(string _1, params object[] _1);

	void LogWarnFormatEx(string _1, params object[] _1);

	void LogErrorFormatEx(string _1, params object[] _1);
}
