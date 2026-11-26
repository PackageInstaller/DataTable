using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class QuestGroupInfos : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "groups")]
	public List<QuestGroupInfo> groups { get; } = new List<QuestGroupInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (QuestGroupInfo group in groups)
		{
			if (group != null)
			{
				ProtoFactory.Recycle(group);
			}
		}
		groups.Clear();
	}
}
