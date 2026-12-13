using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public enum ChatContentType
{
	Text = 1,
	Voice,
	GuildDelegateMission,
	GuildHelpDelegateMission,
	SharedArenaReport,
	VoiceFile,
	GuildRecruit,
	SharedBattleReportCommon,
	Max
}
