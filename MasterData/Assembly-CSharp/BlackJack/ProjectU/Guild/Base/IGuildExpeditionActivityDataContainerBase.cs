using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildExpeditionActivityDataContainerBase
{
	int _0024jdC();

	void _0024JdC(int p1);

	void _0024kdC(ulong p1, ExpeditionBossInfo p2);

	void _0024KdC(ulong p1, int p2);

	void _0024ldC(ulong p1, int p2, int p3, GuildExpeditionFightInfo p4 = null);

	void _0024LdC(ulong p1, int p2, string p3);

	void _0024mdC(ulong p1, int p2, string p3);

	void _0024MdC(ulong p1, int p2, string p3);

	void _0024ndC(ulong p1, int p2, DateTime p3);
}
