using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DungeonTask : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__taskid;

	[ProtoMember(1, Name = "dungeon_id")]
	public uint dungeonId
	{
		get
		{
			return __pbn__dungeonId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonId = value;
		}
	}

	[ProtoMember(2, Name = "taskid")]
	public uint taskid
	{
		get
		{
			return __pbn__taskid.GetValueOrDefault();
		}
		set
		{
			__pbn__taskid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDungeonId(uint dungeonId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonId))
		{
			this.dungeonId = dungeonId;
		}
	}

	public bool ShouldSerializeDungeonId()
	{
		return __pbn__dungeonId.HasValue;
	}

	public void ResetDungeonId()
	{
		__pbn__dungeonId = null;
	}

	public void SetTaskid(uint taskid)
	{
		if (!ProtoPoolBase.CheckDefault(taskid))
		{
			this.taskid = taskid;
		}
	}

	public bool ShouldSerializeTaskid()
	{
		return __pbn__taskid.HasValue;
	}

	public void ResetTaskid()
	{
		__pbn__taskid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetTaskid();
	}
}
