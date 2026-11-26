using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCShortcutBaseSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "item_infos")]
	public List<ShortcutItemInfo> itemInfos { get; } = new List<ShortcutItemInfo>();

	[ProtoMember(2, Name = "favorite_item_ids")]
	public uint[] favoriteItemIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ShortcutItemInfo itemInfo in itemInfos)
		{
			if (itemInfo != null)
			{
				ProtoFactory.Recycle(itemInfo);
			}
		}
		itemInfos.Clear();
		favoriteItemIds = null;
	}
}
