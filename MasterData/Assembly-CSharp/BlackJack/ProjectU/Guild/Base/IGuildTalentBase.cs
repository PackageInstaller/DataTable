using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildTalentBase
{
	GuildTalentStatusInfo _0024Axc(int _1);

	bool _0024bxc(string _1, int _1, bool _1, out int _1);

	int _0024Bxc();

	bool _0024cxc(string _1, int _1, out int _1);

	void _0024dxc(int _1);

	bool _0024Cxc(string _1, out int _1);

	void _0024Dxc();

	int _0024exc(GuildTalentTreeEffectType _1);
}
