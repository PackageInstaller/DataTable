using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildActivityBase
{
	ILBGuildActivityBase _0024Uwc(GuildActivityType _1);

	ILBGuildExpeditionActivityBase _0024vwc();

	bool _0024Vwc(GuildActivityType _1);

	bool _0024wwc(ulong _1);

	ILBGuildActivityBase _0024Wwc(ulong _1);

	bool _0024xwc(string _1, ulong _1, int _1, out int _1);

	bool _0024swc(string _1, ulong _1, int _1, int _1, IEnumerable<int> _1, out int _1);

	bool _0024Swc(string _1, ulong _1, int _1, out int _1);

	bool _0024twc(string _1, ulong _1, int _1);

	void _0024Twc(int _1);

	int _0024uwc();
}
