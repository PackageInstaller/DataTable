using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCSimpleProductInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "products")]
	public List<BagSimpleProduct> products { get; } = new List<BagSimpleProduct>();

	[ProtoMember(2, Name = "reward")]
	public Rewards reward { get; set; }

	[ProtoMember(3, Name = "special_reward")]
	public Rewards specialReward { get; set; }

	[ProtoMember(4, Name = "dels")]
	public uint[] dels { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (BagSimpleProduct product in products)
		{
			if (product != null)
			{
				ProtoFactory.Recycle(product);
			}
		}
		products.Clear();
		if (reward != null)
		{
			ProtoFactory.Recycle(reward);
			reward = null;
		}
		if (specialReward != null)
		{
			ProtoFactory.Recycle(specialReward);
			specialReward = null;
		}
		dels = null;
	}
}
