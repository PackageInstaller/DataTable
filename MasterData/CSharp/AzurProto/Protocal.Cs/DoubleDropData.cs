using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DoubleDropData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__times;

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

	[ProtoMember(2, Name = "times")]
	public uint times
	{
		get
		{
			return __pbn__times.GetValueOrDefault();
		}
		set
		{
			__pbn__times = value;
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

	public void SetTimes(uint times)
	{
		if (!ProtoPoolBase.CheckDefault(times))
		{
			this.times = times;
		}
	}

	public bool ShouldSerializeTimes()
	{
		return __pbn__times.HasValue;
	}

	public void ResetTimes()
	{
		__pbn__times = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetTimes();
	}
}
