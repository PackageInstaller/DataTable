using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildCompExpeditionTeam : IGuildCompExpeditionTeamBase, IGuildCompBase, IGuildExpeditionTeamBase, IGuildExpeditionTeam
{
	void UseExpeditionTeamBySweep(int p1, string p2);
}
