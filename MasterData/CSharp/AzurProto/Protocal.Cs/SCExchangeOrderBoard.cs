using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCExchangeOrderBoard : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "base")]
	public ExchangeOrderBoard @base { get; set; }

	[ProtoMember(2, Name = "rewards")]
	public List<Rewards> rewards { get; } = new List<Rewards>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (@base != null)
		{
			ProtoFactory.Recycle(@base);
			@base = null;
		}
		foreach (Rewards reward in rewards)
		{
			if (reward != null)
			{
				ProtoFactory.Recycle(reward);
			}
		}
		rewards.Clear();
	}
}
