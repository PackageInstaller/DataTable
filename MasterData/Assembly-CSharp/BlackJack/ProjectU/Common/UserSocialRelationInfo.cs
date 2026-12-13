using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class UserSocialRelationInfo
{
	public FriendSocialRelationFlag Flag;

	public List<UserSummary> Friends = new List<UserSummary>();

	public List<UserSummary> Blocks = new List<UserSummary>();

	public List<UserSummary> Inviteds = new List<UserSummary>();
}
