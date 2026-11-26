using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AllChatEmojiInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "bags")]
	public List<ChatEmojiInfo> bags { get; } = new List<ChatEmojiInfo>();

	[ProtoMember(2, Name = "collects")]
	public uint[] collects { get; set; }

	[ProtoMember(3, Name = "collect_dels")]
	public uint[] collectDels { get; set; }

	[ProtoMember(4, Name = "lately_collects")]
	public uint[] latelyCollects { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ChatEmojiInfo bag in bags)
		{
			if (bag != null)
			{
				ProtoFactory.Recycle(bag);
			}
		}
		bags.Clear();
		collects = null;
		collectDels = null;
		latelyCollects = null;
	}
}
