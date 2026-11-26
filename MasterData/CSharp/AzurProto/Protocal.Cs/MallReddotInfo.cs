using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MallReddotInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "diamond_reddot")]
	public List<MallGoodsReddot> diamondReddots { get; } = new List<MallGoodsReddot>();

	[ProtoMember(2, Name = "pay_reddot")]
	public List<MallGoodsReddot> payReddots { get; } = new List<MallGoodsReddot>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (MallGoodsReddot diamondReddot in diamondReddots)
		{
			if (diamondReddot != null)
			{
				ProtoFactory.Recycle(diamondReddot);
			}
		}
		diamondReddots.Clear();
		foreach (MallGoodsReddot payReddot in payReddots)
		{
			if (payReddot != null)
			{
				ProtoFactory.Recycle(payReddot);
			}
		}
		payReddots.Clear();
	}
}
