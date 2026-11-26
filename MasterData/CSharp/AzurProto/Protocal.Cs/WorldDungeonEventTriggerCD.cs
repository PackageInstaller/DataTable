using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldDungeonEventTriggerCD : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__cdEndTime;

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

	[ProtoMember(2, Name = "cd_end_time")]
	public uint cdEndTime
	{
		get
		{
			return __pbn__cdEndTime.GetValueOrDefault();
		}
		set
		{
			__pbn__cdEndTime = value;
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

	public void SetCdEndTime(uint cdEndTime)
	{
		if (!ProtoPoolBase.CheckDefault(cdEndTime))
		{
			this.cdEndTime = cdEndTime;
		}
	}

	public bool ShouldSerializeCdEndTime()
	{
		return __pbn__cdEndTime.HasValue;
	}

	public void ResetCdEndTime()
	{
		__pbn__cdEndTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetCdEndTime();
	}
}
