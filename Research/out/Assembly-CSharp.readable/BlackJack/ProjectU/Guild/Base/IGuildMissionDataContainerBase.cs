using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildMissionDataContainerBase
{
	GuildMissionInfo _0024feC(int p1);

	List<GuildMissionInfo> _0024FeC();

	bool _0024geC(GuildMissionInfo p1);

	bool _0024GeC(int p1);

	void _0024heC(int p1, int p2, int p3);

	void _0024HeC(int p1);

	void _0024ieC(int p1, string p2);
}
