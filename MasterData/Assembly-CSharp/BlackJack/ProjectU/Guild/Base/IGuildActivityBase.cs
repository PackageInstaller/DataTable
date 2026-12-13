using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildActivityBase
{
	ILBGuildActivityBase _0024QAC(GuildActivityType _1);

	ILBGuildExpeditionActivityBase _0024rAC();

	bool _0024RAC(GuildActivityType _1);

	bool _0024sAC(ulong _1);

	ILBGuildActivityBase _0024SAC(ulong _1);

	bool _0024tAC(string _1, ulong _1, int _1, out int _1);

	bool _0024oAC(string _1, ulong _1, int _1, int _1, IEnumerable<int> _1, out int _1);

	bool _0024OAC(string _1, ulong _1, int _1, out int _1);

	bool _0024pAC(string _1, ulong _1, int _1);

	void _0024PAC(int _1);

	int _0024qAC();
}
