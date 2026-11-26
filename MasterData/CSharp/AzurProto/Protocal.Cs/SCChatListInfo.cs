using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCChatListInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "info")]
	public List<FriendChat> infoes { get; } = new List<FriendChat>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (FriendChat info in infoes)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infoes.Clear();
	}
}
