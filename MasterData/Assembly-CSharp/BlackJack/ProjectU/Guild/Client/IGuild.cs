using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuild : IGuildBase, IGuildBasicBase, IGuildMembersBase, IGuildSummaryBase, IGuildMomentBase, IGuildMissionBase, IGuildLogBase, IGuildEventPipeBase, IGuildEventDispatcherBase, IGuildActivityBase, IGuildMailBase, IGuildGMCmdBase, IGuildOperationalActivityBase, IGuildGuildBattleBase, IGuildTalentBase, IGuildExpeditionTeamBase, IGuildBasic, IGuildEventDispatcher, IGuildEventPipe, IGuildMembers, IGuildLog, IGuildMoment, IGuildActivity, IGuildMission, IGuildSummary, IGuildMail, IGuildGMCmd, IGuildOperationalActivity, IGuildGuildBattle, IGuildTalent, IGuildExpeditionTeam, IGuildBattlePve, IGuildBattlePveBase
{
	int Tick();
}
