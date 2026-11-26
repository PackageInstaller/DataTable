using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2InviteJoinTeam : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private string __pbn__playerName;

	private uint? __pbn__targetPlayer;

	private string __pbn__targetPlayerName;

	private long? __pbn__expiredTime;

	private long? __pbn__teamId;

	private CampaignType? __pbn__teamTyp;

	private int? __pbn__site;

	private string __pbn__platformAccountId;

	private string __pbn__platformOnlineId;

	private uint? __pbn__platformType;

	[ProtoMember(1, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(2, Name = "player_name")]
	[DefaultValue("")]
	public string playerName
	{
		get
		{
			return __pbn__playerName ?? "";
		}
		set
		{
			__pbn__playerName = value;
		}
	}

	[ProtoMember(3, Name = "target_player")]
	public uint targetPlayer
	{
		get
		{
			return __pbn__targetPlayer.GetValueOrDefault();
		}
		set
		{
			__pbn__targetPlayer = value;
		}
	}

	[ProtoMember(9, Name = "target_player_name")]
	[DefaultValue("")]
	public string targetPlayerName
	{
		get
		{
			return __pbn__targetPlayerName ?? "";
		}
		set
		{
			__pbn__targetPlayerName = value;
		}
	}

	[ProtoMember(4, Name = "expired_time")]
	public long expiredTime
	{
		get
		{
			return __pbn__expiredTime.GetValueOrDefault();
		}
		set
		{
			__pbn__expiredTime = value;
		}
	}

	[ProtoMember(5, Name = "team_id")]
	public long teamId
	{
		get
		{
			return __pbn__teamId.GetValueOrDefault();
		}
		set
		{
			__pbn__teamId = value;
		}
	}

	[ProtoMember(6, Name = "team_typ")]
	[DefaultValue(CampaignType.CtScene)]
	public CampaignType teamTyp
	{
		get
		{
			return __pbn__teamTyp ?? CampaignType.CtScene;
		}
		set
		{
			__pbn__teamTyp = value;
		}
	}

	[ProtoMember(7, Name = "target")]
	public TeamV2Target target { get; set; }

	[ProtoMember(8, Name = "site")]
	public int site
	{
		get
		{
			return __pbn__site.GetValueOrDefault();
		}
		set
		{
			__pbn__site = value;
		}
	}

	[ProtoMember(10, Name = "platform_account_id")]
	[DefaultValue("")]
	public string platformAccountId
	{
		get
		{
			return __pbn__platformAccountId ?? "";
		}
		set
		{
			__pbn__platformAccountId = value;
		}
	}

	[ProtoMember(11, Name = "platform_online_id")]
	[DefaultValue("")]
	public string platformOnlineId
	{
		get
		{
			return __pbn__platformOnlineId ?? "";
		}
		set
		{
			__pbn__platformOnlineId = value;
		}
	}

	[ProtoMember(12, Name = "platform_type")]
	public uint platformType
	{
		get
		{
			return __pbn__platformType.GetValueOrDefault();
		}
		set
		{
			__pbn__platformType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetPlayerName(string playerName)
	{
		if (!ProtoPoolBase.CheckDefault(playerName))
		{
			this.playerName = playerName;
		}
	}

	public bool ShouldSerializePlayerName()
	{
		return __pbn__playerName != null;
	}

	public void ResetPlayerName()
	{
		__pbn__playerName = null;
	}

	public void SetTargetPlayer(uint targetPlayer)
	{
		if (!ProtoPoolBase.CheckDefault(targetPlayer))
		{
			this.targetPlayer = targetPlayer;
		}
	}

	public bool ShouldSerializeTargetPlayer()
	{
		return __pbn__targetPlayer.HasValue;
	}

	public void ResetTargetPlayer()
	{
		__pbn__targetPlayer = null;
	}

	public void SetTargetPlayerName(string targetPlayerName)
	{
		if (!ProtoPoolBase.CheckDefault(targetPlayerName))
		{
			this.targetPlayerName = targetPlayerName;
		}
	}

	public bool ShouldSerializeTargetPlayerName()
	{
		return __pbn__targetPlayerName != null;
	}

	public void ResetTargetPlayerName()
	{
		__pbn__targetPlayerName = null;
	}

	public void SetExpiredTime(long expiredTime)
	{
		if (!ProtoPoolBase.CheckDefault(expiredTime))
		{
			this.expiredTime = expiredTime;
		}
	}

	public bool ShouldSerializeExpiredTime()
	{
		return __pbn__expiredTime.HasValue;
	}

	public void ResetExpiredTime()
	{
		__pbn__expiredTime = null;
	}

	public void SetTeamId(long teamId)
	{
		if (!ProtoPoolBase.CheckDefault(teamId))
		{
			this.teamId = teamId;
		}
	}

	public bool ShouldSerializeTeamId()
	{
		return __pbn__teamId.HasValue;
	}

	public void ResetTeamId()
	{
		__pbn__teamId = null;
	}

	public void SetTeamTyp(CampaignType teamTyp)
	{
		if (!ProtoPoolBase.CheckDefault(in teamTyp))
		{
			this.teamTyp = teamTyp;
		}
	}

	public bool ShouldSerializeTeamTyp()
	{
		return __pbn__teamTyp.HasValue;
	}

	public void ResetTeamTyp()
	{
		__pbn__teamTyp = null;
	}

	public void SetSite(int site)
	{
		if (!ProtoPoolBase.CheckDefault(site))
		{
			this.site = site;
		}
	}

	public bool ShouldSerializeSite()
	{
		return __pbn__site.HasValue;
	}

	public void ResetSite()
	{
		__pbn__site = null;
	}

	public void SetPlatformAccountId(string platformAccountId)
	{
		if (!ProtoPoolBase.CheckDefault(platformAccountId))
		{
			this.platformAccountId = platformAccountId;
		}
	}

	public bool ShouldSerializePlatformAccountId()
	{
		return __pbn__platformAccountId != null;
	}

	public void ResetPlatformAccountId()
	{
		__pbn__platformAccountId = null;
	}

	public void SetPlatformOnlineId(string platformOnlineId)
	{
		if (!ProtoPoolBase.CheckDefault(platformOnlineId))
		{
			this.platformOnlineId = platformOnlineId;
		}
	}

	public bool ShouldSerializePlatformOnlineId()
	{
		return __pbn__platformOnlineId != null;
	}

	public void ResetPlatformOnlineId()
	{
		__pbn__platformOnlineId = null;
	}

	public void SetPlatformType(uint platformType)
	{
		if (!ProtoPoolBase.CheckDefault(platformType))
		{
			this.platformType = platformType;
		}
	}

	public bool ShouldSerializePlatformType()
	{
		return __pbn__platformType.HasValue;
	}

	public void ResetPlatformType()
	{
		__pbn__platformType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetPlayerName();
		ResetTargetPlayer();
		ResetTargetPlayerName();
		ResetExpiredTime();
		ResetTeamId();
		ResetTeamTyp();
		if (target != null)
		{
			ProtoFactory.Recycle(target);
			target = null;
		}
		ResetSite();
		ResetPlatformAccountId();
		ResetPlatformOnlineId();
		ResetPlatformType();
	}
}
