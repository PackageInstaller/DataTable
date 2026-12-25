using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildActivityBase
{
	ILBGuildActivityBase _0024LBC(GuildActivityType p1);

	ILBGuildExpeditionActivityBase _0024mBC();

	bool _0024MBC(GuildActivityType p1);

	bool _0024nBC(ulong p1);

	ILBGuildActivityBase _0024NBC(ulong p1);

	bool _0024oBC(string p1, ulong p2, int p3, out int p4);

	bool _0024jBC(string p1, ulong p2, int p3, int p4, IEnumerable<int> p5, out int p6);

	bool _0024JBC(string p1, ulong p2, int p3, out int p4);

	bool _0024kBC(string p1, ulong p2, int p3);

	void _0024KBC(int p1);

	int _0024lBC();
}
