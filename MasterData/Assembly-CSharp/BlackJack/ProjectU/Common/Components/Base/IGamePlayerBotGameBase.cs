using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerBotGameBase
{
	int _0024TlD();

	List<CharSimplestInfo> _0024ulD(List<int> p1);

	List<CharInstanceInfo> _0024UlD();

	bool _0024vlD(List<int> p1, out int p2);

	bool _0024VlD(List<int> p1, out int p2);

	bool _0024wlD(int p1, bool p2, out int p3);

	BotGameGSEntryInfo _0024WlD();

	void _0024xlD(BotGameSeasonRedisInfo p1);

	BotGameSeasonRedisInfo _0024XlD();

	void _0024ylD(BotGameBottedInfo p1);

	BotGameBottedInfo _0024YlD();

	bool _0024zlD(int p1, out int p2);

	bool _0024ZlD(out int p1);

	bool _0024aLD(int p1, out int p2);

	bool _0024ALD(int p1, out int p2);

	bool _0024bLD(out int p1);

	void _0024BLD(BotGameAidLogInfo p1);

	List<BotGameAidLogInfo> _0024cLD();
}
