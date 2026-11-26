using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSInviteJoin : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pid;

	private uint? __pbn__position;

	private bool? __pbn__isQuit;

	private uint? __pbn__dungeonId;

	[ProtoMember(1, Name = "pid")]
	public uint pid
	{
		get
		{
			return __pbn__pid.GetValueOrDefault();
		}
		set
		{
			__pbn__pid = value;
		}
	}

	[ProtoMember(2, Name = "position")]
	public uint position
	{
		get
		{
			return __pbn__position.GetValueOrDefault();
		}
		set
		{
			__pbn__position = value;
		}
	}

	[ProtoMember(3, Name = "is_quit")]
	public bool isQuit
	{
		get
		{
			return __pbn__isQuit == true;
		}
		set
		{
			__pbn__isQuit = value;
		}
	}

	[ProtoMember(4, Name = "dungeon_id")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPid(uint pid)
	{
		if (!ProtoPoolBase.CheckDefault(pid))
		{
			this.pid = pid;
		}
	}

	public bool ShouldSerializePid()
	{
		return __pbn__pid.HasValue;
	}

	public void ResetPid()
	{
		__pbn__pid = null;
	}

	public void SetPosition(uint position)
	{
		if (!ProtoPoolBase.CheckDefault(position))
		{
			this.position = position;
		}
	}

	public bool ShouldSerializePosition()
	{
		return __pbn__position.HasValue;
	}

	public void ResetPosition()
	{
		__pbn__position = null;
	}

	public void SetIsQuit(bool isQuit)
	{
		if (!ProtoPoolBase.CheckDefault(isQuit))
		{
			this.isQuit = isQuit;
		}
	}

	public bool ShouldSerializeIsQuit()
	{
		return __pbn__isQuit.HasValue;
	}

	public void ResetIsQuit()
	{
		__pbn__isQuit = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPid();
		ResetPosition();
		ResetIsQuit();
		ResetDungeonId();
	}
}
