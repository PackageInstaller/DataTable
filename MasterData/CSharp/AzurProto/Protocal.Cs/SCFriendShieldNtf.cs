using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFriendShieldNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__friendId;

	private bool? __pbn__bShield;

	[ProtoMember(1, Name = "friend_id")]
	public uint friendId
	{
		get
		{
			return __pbn__friendId.GetValueOrDefault();
		}
		set
		{
			__pbn__friendId = value;
		}
	}

	[ProtoMember(2)]
	public bool bShield
	{
		get
		{
			return __pbn__bShield == true;
		}
		set
		{
			__pbn__bShield = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFriendId(uint friendId)
	{
		if (!ProtoPoolBase.CheckDefault(friendId))
		{
			this.friendId = friendId;
		}
	}

	public bool ShouldSerializeFriendId()
	{
		return __pbn__friendId.HasValue;
	}

	public void ResetFriendId()
	{
		__pbn__friendId = null;
	}

	public void SetBShield(bool bShield)
	{
		if (!ProtoPoolBase.CheckDefault(bShield))
		{
			this.bShield = bShield;
		}
	}

	public bool ShouldSerializeBShield()
	{
		return __pbn__bShield.HasValue;
	}

	public void ResetBShield()
	{
		__pbn__bShield = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFriendId();
		ResetBShield();
	}
}
