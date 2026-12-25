using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildExpeditionTeam : IGuildExpeditionTeamBase
{
	void SaveExpeditionTeam(int p1, List<int> p2);

	GuildExpeditionTeamInfo GetExpeditionTeam(int p1);

	void UseExpeditionTeam(int p1, List<int> p2, string p3);

	List<int> GetInCoolingCharIds();
}
