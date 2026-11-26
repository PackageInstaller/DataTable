using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerActiveInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "group_infos")]
	public List<ActiveGroupInfo> groupInfos { get; } = new List<ActiveGroupInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ActiveGroupInfo groupInfo in groupInfos)
		{
			if (groupInfo != null)
			{
				ProtoFactory.Recycle(groupInfo);
			}
		}
		groupInfos.Clear();
	}
}
