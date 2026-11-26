using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSGetComplexReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__friendPid;

	[ProtoMember(1, Name = "friend_pid")]
	public uint friendPid
	{
		get
		{
			return __pbn__friendPid.GetValueOrDefault();
		}
		set
		{
			__pbn__friendPid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFriendPid(uint friendPid)
	{
		if (!ProtoPoolBase.CheckDefault(friendPid))
		{
			this.friendPid = friendPid;
		}
	}

	public bool ShouldSerializeFriendPid()
	{
		return __pbn__friendPid.HasValue;
	}

	public void ResetFriendPid()
	{
		__pbn__friendPid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFriendPid();
	}
}
