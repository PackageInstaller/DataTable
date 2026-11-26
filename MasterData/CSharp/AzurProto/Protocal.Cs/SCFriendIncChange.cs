using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFriendIncChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "datalist")]
	public List<FriendChangeOne> datalists { get; } = new List<FriendChangeOne>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (FriendChangeOne datalist in datalists)
		{
			if (datalist != null)
			{
				ProtoFactory.Recycle(datalist);
			}
		}
		datalists.Clear();
	}
}
