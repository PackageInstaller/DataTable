using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildTalentBase
{
	GuildTalentStatusInfo _0024RcC(int p1);

	bool _0024scC(string p1, int p2, bool p3, out int p4);

	int _0024ScC();

	bool _0024tcC(string p1, int p2, out int p3);

	void _0024ucC(int p1);

	bool _0024TcC(string p1, out int p2);

	void _0024UcC();

	int _0024vcC(GuildTalentTreeEffectType p1);
}
