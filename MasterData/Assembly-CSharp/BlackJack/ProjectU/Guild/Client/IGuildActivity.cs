using System.Collections.Generic;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildActivity
{
	void OnGuildMemberExpeditionNtf(string _1, ulong _1, int _1, int _1, IEnumerable<int> _1);
}
