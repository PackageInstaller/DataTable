using System;

namespace BlackJack.ProjectU.Common;

[Flags]
public enum FriendSocialRelationFlag
{
	None = 0,
	Friend = 1,
	Block = 2,
	Invited = 4,
	All = Friend | Block | Invited
}
