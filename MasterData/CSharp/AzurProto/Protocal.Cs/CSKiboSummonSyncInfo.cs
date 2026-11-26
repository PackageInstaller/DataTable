using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSKiboSummonSyncInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "kibo")]
	public KiboEntityInfo kibo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (kibo != null)
		{
			ProtoFactory.Recycle(kibo);
			kibo = null;
		}
	}
}
