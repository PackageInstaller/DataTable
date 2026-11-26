using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCStarGiftDataSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "star_gifts")]
	public List<SimpleItem> starGifts { get; } = new List<SimpleItem>();

	[ProtoMember(2, Name = "del_items")]
	public uint[] delItems { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SimpleItem starGift in starGifts)
		{
			if (starGift != null)
			{
				ProtoFactory.Recycle(starGift);
			}
		}
		starGifts.Clear();
		delItems = null;
	}
}
