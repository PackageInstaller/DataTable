using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MailboxSummary : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__totalVisibleCount;

	private uint? __pbn__unreadCount;

	private uint? __pbn__favoriteCount;

	private ulong? __pbn__mailboxVersion;

	private uint? __pbn__unclaimedRewardMailCount;

	[ProtoMember(1, Name = "total_visible_count")]
	public uint totalVisibleCount
	{
		get
		{
			return __pbn__totalVisibleCount.GetValueOrDefault();
		}
		set
		{
			__pbn__totalVisibleCount = value;
		}
	}

	[ProtoMember(2, Name = "unread_count")]
	public uint unreadCount
	{
		get
		{
			return __pbn__unreadCount.GetValueOrDefault();
		}
		set
		{
			__pbn__unreadCount = value;
		}
	}

	[ProtoMember(3, Name = "favorite_count")]
	public uint favoriteCount
	{
		get
		{
			return __pbn__favoriteCount.GetValueOrDefault();
		}
		set
		{
			__pbn__favoriteCount = value;
		}
	}

	[ProtoMember(4, Name = "mailbox_version")]
	public ulong mailboxVersion
	{
		get
		{
			return __pbn__mailboxVersion.GetValueOrDefault();
		}
		set
		{
			__pbn__mailboxVersion = value;
		}
	}

	[ProtoMember(5, Name = "unclaimed_reward_mail_count")]
	public uint unclaimedRewardMailCount
	{
		get
		{
			return __pbn__unclaimedRewardMailCount.GetValueOrDefault();
		}
		set
		{
			__pbn__unclaimedRewardMailCount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTotalVisibleCount(uint totalVisibleCount)
	{
		if (!ProtoPoolBase.CheckDefault(totalVisibleCount))
		{
			this.totalVisibleCount = totalVisibleCount;
		}
	}

	public bool ShouldSerializeTotalVisibleCount()
	{
		return __pbn__totalVisibleCount.HasValue;
	}

	public void ResetTotalVisibleCount()
	{
		__pbn__totalVisibleCount = null;
	}

	public void SetUnreadCount(uint unreadCount)
	{
		if (!ProtoPoolBase.CheckDefault(unreadCount))
		{
			this.unreadCount = unreadCount;
		}
	}

	public bool ShouldSerializeUnreadCount()
	{
		return __pbn__unreadCount.HasValue;
	}

	public void ResetUnreadCount()
	{
		__pbn__unreadCount = null;
	}

	public void SetFavoriteCount(uint favoriteCount)
	{
		if (!ProtoPoolBase.CheckDefault(favoriteCount))
		{
			this.favoriteCount = favoriteCount;
		}
	}

	public bool ShouldSerializeFavoriteCount()
	{
		return __pbn__favoriteCount.HasValue;
	}

	public void ResetFavoriteCount()
	{
		__pbn__favoriteCount = null;
	}

	public void SetMailboxVersion(ulong mailboxVersion)
	{
		if (!ProtoPoolBase.CheckDefault(mailboxVersion))
		{
			this.mailboxVersion = mailboxVersion;
		}
	}

	public bool ShouldSerializeMailboxVersion()
	{
		return __pbn__mailboxVersion.HasValue;
	}

	public void ResetMailboxVersion()
	{
		__pbn__mailboxVersion = null;
	}

	public void SetUnclaimedRewardMailCount(uint unclaimedRewardMailCount)
	{
		if (!ProtoPoolBase.CheckDefault(unclaimedRewardMailCount))
		{
			this.unclaimedRewardMailCount = unclaimedRewardMailCount;
		}
	}

	public bool ShouldSerializeUnclaimedRewardMailCount()
	{
		return __pbn__unclaimedRewardMailCount.HasValue;
	}

	public void ResetUnclaimedRewardMailCount()
	{
		__pbn__unclaimedRewardMailCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTotalVisibleCount();
		ResetUnreadCount();
		ResetFavoriteCount();
		ResetMailboxVersion();
		ResetUnclaimedRewardMailCount();
	}
}
