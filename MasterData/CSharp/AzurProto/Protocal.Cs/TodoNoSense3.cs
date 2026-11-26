using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TodoNoSense3 : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(2, Name = "reward_list")]
	public uint[] rewardLists { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		rewardLists = null;
	}
}
