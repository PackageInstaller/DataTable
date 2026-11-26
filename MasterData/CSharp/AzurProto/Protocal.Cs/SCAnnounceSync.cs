using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAnnounceSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "notics")]
	public List<AnnounceNotice> notics { get; } = new List<AnnounceNotice>();

	[ProtoMember(2, Name = "scrolling")]
	public List<AnnounceNoticeScrolling> scrollings { get; } = new List<AnnounceNoticeScrolling>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (AnnounceNotice notic in notics)
		{
			if (notic != null)
			{
				ProtoFactory.Recycle(notic);
			}
		}
		notics.Clear();
		foreach (AnnounceNoticeScrolling scrolling in scrollings)
		{
			if (scrolling != null)
			{
				ProtoFactory.Recycle(scrolling);
			}
		}
		scrollings.Clear();
	}
}
