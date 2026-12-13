using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IBotGameDataContainerBase
{
	int NextAidLogIndex { get; set; }

	BotGameGSEntryInfo _0024gue(int _1);

	void _0024Gue(BotGameGSEntryInfo _1);

	void _0024hue(int _1, BotGameDisplayInfo _1);

	bool _0024Hue(int _1);

	void _0024iue(int _1, List<CharSimplestInfo> _1);

	void _0024Iue(int _1);

	void _0024jue(int _1, int _1);

	void _0024Jue(int _1, int _1);

	void _0024kue(int _1, int _1, ulong _1);

	void _0024Kue(int _1, int _1);

	void _0024lue(int _1, int _1);

	void _0024Lue(BotGameBottedInfo _1);

	BotGameBottedInfo _0024mue();

	void _0024Mue(BotGameSeasonRedisInfo _1);

	BotGameSeasonRedisInfo _0024nue();

	BotGameAidLogInfo _0024Nue(ulong _1);

	int _0024oue();

	void _0024Oue(int _1, BotGameAidLogInfo _1);

	void _0024pue(BotGameAidLogInfo _1);

	void _0024Pue(ulong _1);

	List<BotGameAidLogInfo> _0024que();
}
