using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SyncHealTextInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1)]
	public List<HealTextInfo> healTextInfos { get; } = new List<HealTextInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (HealTextInfo healTextInfo in healTextInfos)
		{
			if (healTextInfo != null)
			{
				ProtoFactory.Recycle(healTextInfo);
			}
		}
		healTextInfos.Clear();
	}
}
