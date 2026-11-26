using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PopperPartyPlayerPlayStateSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "update_list")]
	public List<PopperPartyPlayerPlayStateInfo> updateLists { get; } = new List<PopperPartyPlayerPlayStateInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PopperPartyPlayerPlayStateInfo updateList in updateLists)
		{
			if (updateList != null)
			{
				ProtoFactory.Recycle(updateList);
			}
		}
		updateLists.Clear();
	}
}
