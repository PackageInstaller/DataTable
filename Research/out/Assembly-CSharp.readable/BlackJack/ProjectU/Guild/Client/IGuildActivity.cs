using System.Collections.Generic;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildActivity
{
	void OnGuildMemberExpeditionNtf(string p1, ulong p2, int p3, int p4, IEnumerable<int> p5);
}
