using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildTalentBase
{
	GuildTalentStatusInfo _0024WbC(int _1);

	bool _0024xbC(string _1, int _1, bool _1, out int _1);

	int _0024XbC();

	bool _0024ybC(string _1, int _1, out int _1);

	void _0024zbC(int _1);

	bool _0024YbC(string _1, out int _1);

	void _0024ZbC();

	int _0024aBC(GuildTalentTreeEffectType _1);
}
