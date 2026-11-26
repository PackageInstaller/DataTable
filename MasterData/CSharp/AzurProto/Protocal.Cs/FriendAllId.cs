using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FriendAllId : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "apply")]
	public List<OtherId> applies { get; } = new List<OtherId>();

	[ProtoMember(2, Name = "ban")]
	public List<OtherId> bans { get; } = new List<OtherId>();

	[ProtoMember(3, Name = "recent")]
	public List<OtherId> recents { get; } = new List<OtherId>();

	[ProtoMember(4, Name = "friends")]
	public List<FriendId> friends { get; } = new List<FriendId>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (OtherId apply in applies)
		{
			if (apply != null)
			{
				ProtoFactory.Recycle(apply);
			}
		}
		applies.Clear();
		foreach (OtherId ban in bans)
		{
			if (ban != null)
			{
				ProtoFactory.Recycle(ban);
			}
		}
		bans.Clear();
		foreach (OtherId recent in recents)
		{
			if (recent != null)
			{
				ProtoFactory.Recycle(recent);
			}
		}
		recents.Clear();
		foreach (FriendId friend in friends)
		{
			if (friend != null)
			{
				ProtoFactory.Recycle(friend);
			}
		}
		friends.Clear();
	}
}
