using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CollectionHandbookInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private uint? __pbn__id;

	private ulong? __pbn__firstGetTime;

	[ProtoMember(1, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "id")]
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

	[ProtoMember(3, Name = "first_get_time")]
	public ulong firstGetTime
	{
		get
		{
			return __pbn__firstGetTime.GetValueOrDefault();
		}
		set
		{
			__pbn__firstGetTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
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

	public void SetFirstGetTime(ulong firstGetTime)
	{
		if (!ProtoPoolBase.CheckDefault(firstGetTime))
		{
			this.firstGetTime = firstGetTime;
		}
	}

	public bool ShouldSerializeFirstGetTime()
	{
		return __pbn__firstGetTime.HasValue;
	}

	public void ResetFirstGetTime()
	{
		__pbn__firstGetTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetId();
		ResetFirstGetTime();
	}
}
