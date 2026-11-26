using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCMultiCampaignInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "camp")]
	public List<MultiCampaignInfo> camps { get; } = new List<MultiCampaignInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (MultiCampaignInfo camp in camps)
		{
			if (camp != null)
			{
				ProtoFactory.Recycle(camp);
			}
		}
		camps.Clear();
	}
}
