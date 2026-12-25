using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IBotGameDataContainerBase
{
	int NextAidLogIndex { get; set; }

	BotGameGSEntryInfo _0024vve(int p1);

	void _0024Vve(BotGameGSEntryInfo p1);

	void _0024wve(int p1, BotGameDisplayInfo p2);

	bool _0024Wve(int p1);

	void _0024xve(int p1, List<CharSimplestInfo> p2);

	void _0024Xve(int p1);

	void _0024yve(int p1, int p2);

	void _0024Yve(int p1, int p2);

	void _0024zve(int p1, int p2, ulong p3);

	void _0024Zve(int p1, int p2);

	void _0024aVe(int p1, int p2);

	void _0024AVe(BotGameBottedInfo p1);

	BotGameBottedInfo _0024bVe();

	void _0024BVe(BotGameSeasonRedisInfo p1);

	BotGameSeasonRedisInfo _0024cVe();

	BotGameAidLogInfo _0024CVe(ulong p1);

	int _0024dVe();

	void _0024DVe(int p1, BotGameAidLogInfo p2);

	void _0024eVe(BotGameAidLogInfo p1);

	void _0024EVe(ulong p1);

	List<BotGameAidLogInfo> _0024fVe();
}
