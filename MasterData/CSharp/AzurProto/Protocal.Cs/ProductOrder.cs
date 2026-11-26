using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ProductOrder : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__count;

	private ulong? __pbn__startTime;

	private uint? __pbn__finishCount;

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

	[ProtoMember(2, Name = "count")]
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

	[ProtoMember(3, Name = "start_time")]
	public ulong startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
		}
	}

	[ProtoMember(4, Name = "finish_count")]
	public uint finishCount
	{
		get
		{
			return __pbn__finishCount.GetValueOrDefault();
		}
		set
		{
			__pbn__finishCount = value;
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

	public void SetStartTime(ulong startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
	}

	public void SetFinishCount(uint finishCount)
	{
		if (!ProtoPoolBase.CheckDefault(finishCount))
		{
			this.finishCount = finishCount;
		}
	}

	public bool ShouldSerializeFinishCount()
	{
		return __pbn__finishCount.HasValue;
	}

	public void ResetFinishCount()
	{
		__pbn__finishCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetCount();
		ResetStartTime();
		ResetFinishCount();
	}
}
