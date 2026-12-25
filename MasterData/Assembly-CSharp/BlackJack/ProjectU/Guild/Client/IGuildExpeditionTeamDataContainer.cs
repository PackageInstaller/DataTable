using System.Collections.Generic;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildExpeditionTeamDataContainer : IGuildExpeditionTeamDataContainerBase
{
	GuildMemberExpeditionTeamInfo GetUserTeam();

	void SetUserTeam(int p1, List<int> p2);

	void SetTeamCD(int p1);
}
