using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ProductRecord : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private ulong? __pbn__time;

	private uint? __pbn__count;

	private bool? __pbn__unlock;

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

	[ProtoMember(2, Name = "time")]
	public ulong time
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

	[ProtoMember(3, Name = "count")]
	public uint count
	{
		get
		{
			return __pbn__count.GetValueOrDefault();
		}
		set
		{
			__pbn__count = value;
		}
	}

	[ProtoMember(4, Name = "unlock")]
	public bool unlock
	{
		get
		{
			return __pbn__unlock == true;
		}
		set
		{
			__pbn__unlock = value;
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

	public void SetTime(ulong time)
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

	public void SetCount(uint count)
	{
		if (!ProtoPoolBase.CheckDefault(count))
		{
			this.count = count;
		}
	}

	public bool ShouldSerializeCount()
	{
		return __pbn__count.HasValue;
	}

	public void ResetCount()
	{
		__pbn__count = null;
	}

	public void SetUnlock(bool unlock)
	{
		if (!ProtoPoolBase.CheckDefault(unlock))
		{
			this.unlock = unlock;
		}
	}

	public bool ShouldSerializeUnlock()
	{
		return __pbn__unlock.HasValue;
	}

	public void ResetUnlock()
	{
		__pbn__unlock = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetTime();
		ResetCount();
		ResetUnlock();
	}
}
