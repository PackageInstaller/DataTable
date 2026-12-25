using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerContextEnv
{
	void Flush();

	void FlushRankList();

	IOperateLog GetOperateLog();

	int GetBornChannelId();

	int GetBornChannelIdFromUserId(string p1);

	int GetCurrChannelIdFromUserId(string p1);

	string GetGuildName();

	BattleBase GetBattleFromContextByGM();

	void LogDebug(string p1);

	void LogDebugFormatEx(string p1, params object[] p2);

	void LogWarnFormatEx(string p1, params object[] p2);

	void LogErrorFormatEx(string p1, params object[] p2);
}
