using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSReplyInviteJoin : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isAccept;

	private ulong? __pbn__inviteId;

	private uint? __pbn__dungeonId;

	[ProtoMember(1, Name = "is_accept")]
	public bool isAccept
	{
		get
		{
			return __pbn__isAccept == true;
		}
		set
		{
			__pbn__isAccept = value;
		}
	}

	[ProtoMember(2, Name = "invite_id")]
	public ulong inviteId
	{
		get
		{
			return __pbn__inviteId.GetValueOrDefault();
		}
		set
		{
			__pbn__inviteId = value;
		}
	}

	[ProtoMember(3, Name = "dungeon_id")]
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

	public void SetIsAccept(bool isAccept)
	{
		if (!ProtoPoolBase.CheckDefault(isAccept))
		{
			this.isAccept = isAccept;
		}
	}

	public bool ShouldSerializeIsAccept()
	{
		return __pbn__isAccept.HasValue;
	}

	public void ResetIsAccept()
	{
		__pbn__isAccept = null;
	}

	public void SetInviteId(ulong inviteId)
	{
		if (!ProtoPoolBase.CheckDefault(inviteId))
		{
			this.inviteId = inviteId;
		}
	}

	public bool ShouldSerializeInviteId()
	{
		return __pbn__inviteId.HasValue;
	}

	public void ResetInviteId()
	{
		__pbn__inviteId = null;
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
		ResetIsAccept();
		ResetInviteId();
		ResetDungeonId();
	}
}
