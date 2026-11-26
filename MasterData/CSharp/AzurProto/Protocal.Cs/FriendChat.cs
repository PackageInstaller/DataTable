using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FriendChat : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__readOrder;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "chats")]
	public List<ChatInfo> chats { get; } = new List<ChatInfo>();

	[ProtoMember(10, Name = "read_order")]
	public uint readOrder
	{
		get
		{
			return __pbn__readOrder.GetValueOrDefault();
		}
		set
		{
			__pbn__readOrder = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetReadOrder(uint readOrder)
	{
		if (!ProtoPoolBase.CheckDefault(readOrder))
		{
			this.readOrder = readOrder;
		}
	}

	public bool ShouldSerializeReadOrder()
	{
		return __pbn__readOrder.HasValue;
	}

	public void ResetReadOrder()
	{
		__pbn__readOrder = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		foreach (ChatInfo chat in chats)
		{
			if (chat != null)
			{
				ProtoFactory.Recycle(chat);
			}
		}
		chats.Clear();
		ResetReadOrder();
	}
}
