using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FishPond : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pondId;

	private uint? __pbn__count;

	private uint? __pbn__refreshTime;

	[ProtoMember(1, Name = "pond_id")]
	public uint pondId
	{
		get
		{
			return __pbn__pondId.GetValueOrDefault();
		}
		set
		{
			__pbn__pondId = value;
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

	[ProtoMember(3, Name = "refresh_time")]
	public uint refreshTime
	{
		get
		{
			return __pbn__refreshTime.GetValueOrDefault();
		}
		set
		{
			__pbn__refreshTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPondId(uint pondId)
	{
		if (!ProtoPoolBase.CheckDefault(pondId))
		{
			this.pondId = pondId;
		}
	}

	public bool ShouldSerializePondId()
	{
		return __pbn__pondId.HasValue;
	}

	public void ResetPondId()
	{
		__pbn__pondId = null;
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

	public void SetRefreshTime(uint refreshTime)
	{
		if (!ProtoPoolBase.CheckDefault(refreshTime))
		{
			this.refreshTime = refreshTime;
		}
	}

	public bool ShouldSerializeRefreshTime()
	{
		return __pbn__refreshTime.HasValue;
	}

	public void ResetRefreshTime()
	{
		__pbn__refreshTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPondId();
		ResetCount();
		ResetRefreshTime();
	}
}
