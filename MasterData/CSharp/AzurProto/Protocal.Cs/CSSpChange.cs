using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSpChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "chg_infos")]
	public List<SPChangeInfo> chgInfos { get; } = new List<SPChangeInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SPChangeInfo chgInfo in chgInfos)
		{
			if (chgInfo != null)
			{
				ProtoFactory.Recycle(chgInfo);
			}
		}
		chgInfos.Clear();
	}
}
