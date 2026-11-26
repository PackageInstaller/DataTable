using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2Target : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonSystemId;

	private ulong? __pbn__dungeonEndTime;

	[ProtoMember(1, Name = "dungeon_system_id")]
	public uint dungeonSystemId
	{
		get
		{
			return __pbn__dungeonSystemId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonSystemId = value;
		}
	}

	[ProtoMember(2, Name = "dungeon_end_time")]
	public ulong dungeonEndTime
	{
		get
		{
			return __pbn__dungeonEndTime.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonEndTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDungeonSystemId(uint dungeonSystemId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonSystemId))
		{
			this.dungeonSystemId = dungeonSystemId;
		}
	}

	public bool ShouldSerializeDungeonSystemId()
	{
		return __pbn__dungeonSystemId.HasValue;
	}

	public void ResetDungeonSystemId()
	{
		__pbn__dungeonSystemId = null;
	}

	public void SetDungeonEndTime(ulong dungeonEndTime)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonEndTime))
		{
			this.dungeonEndTime = dungeonEndTime;
		}
	}

	public bool ShouldSerializeDungeonEndTime()
	{
		return __pbn__dungeonEndTime.HasValue;
	}

	public void ResetDungeonEndTime()
	{
		__pbn__dungeonEndTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonSystemId();
		ResetDungeonEndTime();
	}
}
