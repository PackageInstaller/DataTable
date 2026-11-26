using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopSite : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "sites")]
	public List<NestCoopSiteInfo> sites { get; } = new List<NestCoopSiteInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (NestCoopSiteInfo site in sites)
		{
			if (site != null)
			{
				ProtoFactory.Recycle(site);
			}
		}
		sites.Clear();
	}
}
