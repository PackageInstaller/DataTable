using System.Collections.Generic;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildExpeditionTeamDataContainer : IGuildExpeditionTeamDataContainerBase
{
	GuildMemberExpeditionTeamInfo GetUserTeam();

	void SetUserTeam(int _1, List<int> _1);

	void SetTeamCD(int _1);
}
