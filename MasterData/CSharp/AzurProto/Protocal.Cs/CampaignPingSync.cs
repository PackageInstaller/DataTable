using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CampaignPingSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "pings")]
	public List<CampaignPlayerPing> pings { get; } = new List<CampaignPlayerPing>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CampaignPlayerPing ping in pings)
		{
			if (ping != null)
			{
				ProtoFactory.Recycle(ping);
			}
		}
		pings.Clear();
	}
}
