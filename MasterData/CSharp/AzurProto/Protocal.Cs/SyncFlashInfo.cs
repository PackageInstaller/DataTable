using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SyncFlashInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1)]
	public List<FlashInfo> flashInfos { get; } = new List<FlashInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (FlashInfo flashInfo in flashInfos)
		{
			if (flashInfo != null)
			{
				ProtoFactory.Recycle(flashInfo);
			}
		}
		flashInfos.Clear();
	}
}
