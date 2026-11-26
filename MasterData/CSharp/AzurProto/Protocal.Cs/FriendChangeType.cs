using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FriendChangeType
{
	FriendChangeTypeNone = 0,
	Add2FriendList = 1,
	Add2BlackList = 2,
	Add2ApplyList = 4,
	DelFromFriendList = 8,
	DelFromBlackList = 0x10,
	DelFromApplyList = 0x20,
	ClearApplyList = 0x40
}
