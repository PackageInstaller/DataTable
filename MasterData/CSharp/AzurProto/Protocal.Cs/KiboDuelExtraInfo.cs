using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelExtraInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "activity_info")]
	public KiboDuelActInfo activityInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (activityInfo != null)
		{
			ProtoFactory.Recycle(activityInfo);
			activityInfo = null;
		}
	}
}
