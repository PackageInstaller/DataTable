using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TeamInviteInfo
{
	public SectionTeamMember Inviter;

	public int TeamInstanceId;

	public GameFunctionType GameFunctionType;

	public int SectionId;

	public DateTime TimeOut;
}
