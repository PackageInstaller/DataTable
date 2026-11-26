using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2InviteJoinTeamReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__teamId;

	private uint? __pbn__playerId;

	private int? __pbn__site;

	[ProtoMember(1, Name = "team_id")]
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

	[ProtoMember(2, Name = "player_id")]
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

	[ProtoMember(3, Name = "site")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTeamId();
		ResetPlayerId();
		ResetSite();
	}
}
