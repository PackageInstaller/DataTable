using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSBufChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "chgInfo")]
	public List<BufChgInfo> chgInfoes { get; } = new List<BufChgInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (BufChgInfo chgInfo in chgInfoes)
		{
			if (chgInfo != null)
			{
				ProtoFactory.Recycle(chgInfo);
			}
		}
		chgInfoes.Clear();
	}
}
