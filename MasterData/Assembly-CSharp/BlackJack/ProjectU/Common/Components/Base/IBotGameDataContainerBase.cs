using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IBotGameDataContainerBase
{
	int NextAidLogIndex { get; set; }

	BotGameGSEntryInfo _0024mNe(int _1);

	void _0024MNe(BotGameGSEntryInfo _1);

	void _0024nNe(int _1, BotGameDisplayInfo _1);

	bool _0024NNe(int _1);

	void _0024oNe(int _1, List<CharSimplestInfo> _1);

	void _0024ONe(int _1);

	void _0024pNe(int _1, int _1);

	void _0024PNe(int _1, int _1);

	void _0024qNe(int _1, int _1, ulong _1);

	void _0024QNe(int _1, int _1);

	void _0024rNe(int _1, int _1);

	void _0024RNe(BotGameBottedInfo _1);

	BotGameBottedInfo _0024sNe();

	void _0024SNe(BotGameSeasonRedisInfo _1);

	BotGameSeasonRedisInfo _0024tNe();

	BotGameAidLogInfo _0024TNe(ulong _1);

	int _0024uNe();

	void _0024UNe(int _1, BotGameAidLogInfo _1);

	void _0024vNe(BotGameAidLogInfo _1);

	void _0024VNe(ulong _1);

	List<BotGameAidLogInfo> _0024wNe();
}
