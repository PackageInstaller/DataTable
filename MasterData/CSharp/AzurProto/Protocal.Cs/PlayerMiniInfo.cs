using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerMiniInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__zoneId;

	private byte[] __pbn__name;

	private byte[] __pbn__head;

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

	[ProtoMember(2, Name = "zone_id")]
	public uint zoneId
	{
		get
		{
			return __pbn__zoneId.GetValueOrDefault();
		}
		set
		{
			__pbn__zoneId = value;
		}
	}

	[ProtoMember(3, Name = "name")]
	public byte[] name
	{
		get
		{
			return __pbn__name;
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(4, Name = "head")]
	public byte[] head
	{
		get
		{
			return __pbn__head;
		}
		set
		{
			__pbn__head = value;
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

	public void SetZoneId(uint zoneId)
	{
		if (!ProtoPoolBase.CheckDefault(zoneId))
		{
			this.zoneId = zoneId;
		}
	}

	public bool ShouldSerializeZoneId()
	{
		return __pbn__zoneId.HasValue;
	}

	public void ResetZoneId()
	{
		__pbn__zoneId = null;
	}

	public void SetName(byte[] name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetHead(byte[] head)
	{
		if (!ProtoPoolBase.CheckDefault(head))
		{
			this.head = head;
		}
	}

	public bool ShouldSerializeHead()
	{
		return __pbn__head != null;
	}

	public void ResetHead()
	{
		__pbn__head = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetZoneId();
		ResetName();
		ResetHead();
	}
}
