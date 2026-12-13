using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildExpeditionActivityDataContainerBase
{
	int _0024ocC();

	void _0024OcC(int _1);

	void _0024pcC(ulong _1, ExpeditionBossInfo _1);

	void _0024PcC(ulong _1, int _1);

	void _0024qcC(ulong _1, int _1, int _1, GuildExpeditionFightInfo _1 = null);

	void _0024QcC(ulong _1, int _1, string _1);

	void _0024rcC(ulong _1, int _1, string _1);

	void _0024RcC(ulong _1, int _1, string _1);

	void _0024scC(ulong _1, int _1, DateTime _1);
}
