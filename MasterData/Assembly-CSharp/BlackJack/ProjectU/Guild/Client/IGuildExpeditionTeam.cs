using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildExpeditionTeam : IGuildExpeditionTeamBase
{
	void SaveExpeditionTeam(int _1, List<int> _1);

	GuildExpeditionTeamInfo GetExpeditionTeam(int _1);

	void UseExpeditionTeam(int _1, List<int> _1, string _1);

	List<int> GetInCoolingCharIds();
}
