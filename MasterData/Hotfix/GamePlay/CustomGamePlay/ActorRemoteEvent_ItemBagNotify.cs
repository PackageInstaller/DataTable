using System;
using CSnap.Core;

namespace CustomGamePlay;

public class ActorRemoteEvent_ItemBagNotify : BaseActorRemoteEvent
{
	public VersionList<ItemData> ItemDatas = new VersionList<ItemData>();

	public int PopupMsgTextEnable;

	public override int SerializedId => 1836882238;

	public ActorRemoteEvent_ItemBagNotify()
	{
		CmdType = 15;
	}

	public override void Reset()
	{
		ItemDatas.Clear();
		PopupMsgTextEnable = 0;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueVersionList(ItemDatas);
		stream.AddInt(PopupMsgTextEnable);
		stream.AddUShort(CmdType);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		stream.ReadValueVersionList(ItemDatas);
		PopupMsgTextEnable = stream.ReadInt();
		CmdType = stream.ReadUShort();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		ActorRemoteEvent_ItemBagNotify actorRemoteEvent_ItemBagNotify = (ActorRemoteEvent_ItemBagNotify)obj;
		if (ItemDatas.Version == actorRemoteEvent_ItemBagNotify.ItemDatas.Version && PopupMsgTextEnable == actorRemoteEvent_ItemBagNotify.PopupMsgTextEnable)
		{
			return CmdType == actorRemoteEvent_ItemBagNotify.CmdType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(ItemDatas, PopupMsgTextEnable, CmdType));
	}
}
