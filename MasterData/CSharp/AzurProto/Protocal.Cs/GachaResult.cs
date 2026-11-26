using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GachaResult : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "main_item", IsRequired = true)]
	public RewardItemInfo mainItem { get; set; }

	[ProtoMember(2, Name = "extra_item")]
	public List<RewardItemInfo> extraItems { get; } = new List<RewardItemInfo>();

	[ProtoMember(3, Name = "transform_item")]
	public RewardItemInfo transformItem { get; set; }

	[ProtoMember(4, Name = "gacha_surprise")]
	public GachaSurprise gachaSurprise { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (mainItem != null)
		{
			ProtoFactory.Recycle(mainItem);
			mainItem = null;
		}
		foreach (RewardItemInfo extraItem in extraItems)
		{
			if (extraItem != null)
			{
				ProtoFactory.Recycle(extraItem);
			}
		}
		extraItems.Clear();
		if (transformItem != null)
		{
			ProtoFactory.Recycle(transformItem);
			transformItem = null;
		}
		if (gachaSurprise != null)
		{
			ProtoFactory.Recycle(gachaSurprise);
			gachaSurprise = null;
		}
	}
}
