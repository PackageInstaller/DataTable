using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ServerBTTreeDebugSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "state")]
	public List<ServerBTTreeState> states { get; } = new List<ServerBTTreeState>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ServerBTTreeState state in states)
		{
			if (state != null)
			{
				ProtoFactory.Recycle(state);
			}
		}
		states.Clear();
	}
}
