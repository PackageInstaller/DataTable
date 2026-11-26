using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHeartBeat : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "client_time")]
	public CommonTime clientTime { get; set; }

	[ProtoMember(2, Name = "server_time")]
	public CommonTime serverTime { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (clientTime != null)
		{
			ProtoFactory.Recycle(clientTime);
			clientTime = null;
		}
		if (serverTime != null)
		{
			ProtoFactory.Recycle(serverTime);
			serverTime = null;
		}
	}
}
