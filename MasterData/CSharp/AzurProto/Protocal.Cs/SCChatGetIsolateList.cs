using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCChatGetIsolateList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "isolates")]
	public uint[] isolates { get; set; }

	[ProtoMember(2, Name = "lists")]
	public List<ChatIsolateItem> lists { get; } = new List<ChatIsolateItem>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		isolates = null;
		foreach (ChatIsolateItem list in lists)
		{
			if (list != null)
			{
				ProtoFactory.Recycle(list);
			}
		}
		lists.Clear();
	}
}
