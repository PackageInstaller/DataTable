using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCWorldMapTakeElevator : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "obj")]
	public WorldObj obj { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (obj != null)
		{
			ProtoFactory.Recycle(obj);
			obj = null;
		}
	}
}
