using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EntityTransform : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "position")]
	public EntityPosition position { get; set; }

	[ProtoMember(2, Name = "rotation")]
	public EntityRotation rotation { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (position != null)
		{
			ProtoFactory.Recycle(position);
			position = null;
		}
		if (rotation != null)
		{
			ProtoFactory.Recycle(rotation);
			rotation = null;
		}
	}
}
