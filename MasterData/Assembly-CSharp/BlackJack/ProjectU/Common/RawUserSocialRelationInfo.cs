using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class RawUserSocialRelationInfo
{
	public FriendSocialRelationFlag Flag;

	public List<string> Friends = new List<string>();

	public List<string> Blocks = new List<string>();

	public List<string> Inviteds = new List<string>();
}
