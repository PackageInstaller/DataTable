using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCGetSavePoints : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "save_points")]
	public SavePointList savePoints { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (savePoints != null)
		{
			ProtoFactory.Recycle(savePoints);
			savePoints = null;
		}
	}
}
