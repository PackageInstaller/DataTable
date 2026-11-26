using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ConditionRecord : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "condition_id")]
	public uint[] conditionIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		conditionIds = null;
	}
}
