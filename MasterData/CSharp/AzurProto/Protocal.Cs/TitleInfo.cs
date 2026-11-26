using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TitleInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__type;

	private uint? __pbn__deadtime;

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

	[ProtoMember(2, Name = "type")]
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

	[ProtoMember(3, Name = "deadtime")]
	public uint deadtime
	{
		get
		{
			return __pbn__deadtime.GetValueOrDefault();
		}
		set
		{
			__pbn__deadtime = value;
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

	public void SetDeadtime(uint deadtime)
	{
		if (!ProtoPoolBase.CheckDefault(deadtime))
		{
			this.deadtime = deadtime;
		}
	}

	public bool ShouldSerializeDeadtime()
	{
		return __pbn__deadtime.HasValue;
	}

	public void ResetDeadtime()
	{
		__pbn__deadtime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetType();
		ResetDeadtime();
	}
}
