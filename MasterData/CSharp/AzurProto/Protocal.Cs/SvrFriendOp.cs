using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SvrFriendOp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__opid;

	private uint? __pbn__time;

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

	[ProtoMember(2, Name = "opid")]
	public uint opid
	{
		get
		{
			return __pbn__opid.GetValueOrDefault();
		}
		set
		{
			__pbn__opid = value;
		}
	}

	[ProtoMember(3, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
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

	public void SetOpid(uint opid)
	{
		if (!ProtoPoolBase.CheckDefault(opid))
		{
			this.opid = opid;
		}
	}

	public bool ShouldSerializeOpid()
	{
		return __pbn__opid.HasValue;
	}

	public void ResetOpid()
	{
		__pbn__opid = null;
	}

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetOpid();
		ResetTime();
	}
}
