using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EcologyGroup : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mapId;

	private uint? __pbn__groupId;

	private uint? __pbn__nextTime;

	[ProtoMember(1, Name = "map_id")]
	public uint mapId
	{
		get
		{
			return __pbn__mapId.GetValueOrDefault();
		}
		set
		{
			__pbn__mapId = value;
		}
	}

	[ProtoMember(2, Name = "group_id")]
	public uint groupId
	{
		get
		{
			return __pbn__groupId.GetValueOrDefault();
		}
		set
		{
			__pbn__groupId = value;
		}
	}

	[ProtoMember(3, Name = "next_time")]
	public uint nextTime
	{
		get
		{
			return __pbn__nextTime.GetValueOrDefault();
		}
		set
		{
			__pbn__nextTime = value;
		}
	}

	[ProtoMember(4, Name = "id_list")]
	public uint[] idLists { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMapId(uint mapId)
	{
		if (!ProtoPoolBase.CheckDefault(mapId))
		{
			this.mapId = mapId;
		}
	}

	public bool ShouldSerializeMapId()
	{
		return __pbn__mapId.HasValue;
	}

	public void ResetMapId()
	{
		__pbn__mapId = null;
	}

	public void SetGroupId(uint groupId)
	{
		if (!ProtoPoolBase.CheckDefault(groupId))
		{
			this.groupId = groupId;
		}
	}

	public bool ShouldSerializeGroupId()
	{
		return __pbn__groupId.HasValue;
	}

	public void ResetGroupId()
	{
		__pbn__groupId = null;
	}

	public void SetNextTime(uint nextTime)
	{
		if (!ProtoPoolBase.CheckDefault(nextTime))
		{
			this.nextTime = nextTime;
		}
	}

	public bool ShouldSerializeNextTime()
	{
		return __pbn__nextTime.HasValue;
	}

	public void ResetNextTime()
	{
		__pbn__nextTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMapId();
		ResetGroupId();
		ResetNextTime();
		idLists = null;
	}
}
