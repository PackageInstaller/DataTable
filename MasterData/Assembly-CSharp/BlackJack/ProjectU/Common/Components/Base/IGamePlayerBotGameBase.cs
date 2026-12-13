using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerBotGameBase
{
	int _0024tfD();

	List<CharSimplestInfo> _0024TfD(List<int> _1);

	List<CharInstanceInfo> _0024ufD();

	bool _0024UfD(List<int> _1, out int _1);

	bool _0024vfD(List<int> _1, out int _1);

	bool _0024VfD(int _1, bool _1, out int _1);

	BotGameGSEntryInfo _0024wfD();

	void _0024WfD(BotGameSeasonRedisInfo _1);

	BotGameSeasonRedisInfo _0024xfD();

	void _0024XfD(BotGameBottedInfo _1);

	BotGameBottedInfo _0024yfD();

	bool _0024YfD(int _1, out int _1);

	bool _0024zfD(out int _1);

	bool _0024ZfD(int _1, out int _1);

	bool _0024aFD(int _1, out int _1);

	bool _0024AFD(out int _1);

	void _0024bFD(BotGameAidLogInfo _1);

	List<BotGameAidLogInfo> _0024BFD();
}
