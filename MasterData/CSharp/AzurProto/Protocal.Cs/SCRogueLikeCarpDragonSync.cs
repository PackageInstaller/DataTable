using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRogueLikeCarpDragonSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "carp_dragon_data")]
	public RogueLikeCarpDragonData carpDragonData { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (carpDragonData != null)
		{
			ProtoFactory.Recycle(carpDragonData);
			carpDragonData = null;
		}
	}
}
