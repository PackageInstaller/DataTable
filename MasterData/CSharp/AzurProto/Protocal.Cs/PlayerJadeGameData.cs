using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerJadeGameData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "task_list")]
	public uint[] taskLists { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		taskLists = null;
	}
}
