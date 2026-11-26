using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRogueLikePlayableTimerStartReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
	}
}
