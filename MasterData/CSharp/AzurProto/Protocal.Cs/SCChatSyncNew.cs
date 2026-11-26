using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCChatSyncNew : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "chat_infos")]
	public List<FriendChat> chatInfos { get; } = new List<FriendChat>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (FriendChat chatInfo in chatInfos)
		{
			if (chatInfo != null)
			{
				ProtoFactory.Recycle(chatInfo);
			}
		}
		chatInfos.Clear();
	}
}
