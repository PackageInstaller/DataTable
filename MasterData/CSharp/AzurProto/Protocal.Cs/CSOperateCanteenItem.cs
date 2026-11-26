using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSOperateCanteenItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__counts;

	private uint? __pbn__guid;

	[ProtoMember(1, Name = "counts")]
	public uint counts
	{
		get
		{
			return __pbn__counts.GetValueOrDefault();
		}
		set
		{
			__pbn__counts = value;
		}
	}

	[ProtoMember(2, Name = "guid")]
	public uint guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCounts(uint counts)
	{
		if (!ProtoPoolBase.CheckDefault(counts))
		{
			this.counts = counts;
		}
	}

	public bool ShouldSerializeCounts()
	{
		return __pbn__counts.HasValue;
	}

	public void ResetCounts()
	{
		__pbn__counts = null;
	}

	public void SetGuid(uint guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCounts();
		ResetGuid();
	}
}
