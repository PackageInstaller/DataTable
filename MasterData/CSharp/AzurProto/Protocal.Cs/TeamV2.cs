using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2 : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__teamId;

	private CampaignType? __pbn__typ;

	private uint? __pbn__captain;

	private TeamV2State? __pbn__state;

	private long? __pbn__urgeTime;

	private bool? __pbn__worldInviting;

	private long? __pbn__changeVoteTime;

	private long? __pbn__preStartTime;

	private long? __pbn__startTime;

	private long? __pbn__matchTime;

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

	[ProtoMember(2, Name = "typ")]
	[DefaultValue(CampaignType.CtScene)]
	public CampaignType typ
	{
		get
		{
			return __pbn__typ ?? CampaignType.CtScene;
		}
		set
		{
			__pbn__typ = value;
		}
	}

	[ProtoMember(3, Name = "captain")]
	public uint captain
	{
		get
		{
			return __pbn__captain.GetValueOrDefault();
		}
		set
		{
			__pbn__captain = value;
		}
	}

	[ProtoMember(5, Name = "member_list")]
	public List<TeamV2Member> memberLists { get; } = new List<TeamV2Member>();

	[ProtoMember(6, Name = "target")]
	public TeamV2Target target { get; set; }

	[ProtoMember(15, Name = "limit")]
	public TeamV2Limit limit { get; set; }

	[ProtoMember(4, Name = "state")]
	[DefaultValue(TeamV2State.TsInvalid)]
	public TeamV2State state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(14, Name = "urge_time")]
	public long urgeTime
	{
		get
		{
			return __pbn__urgeTime.GetValueOrDefault();
		}
		set
		{
			__pbn__urgeTime = value;
		}
	}

	[ProtoMember(19, Name = "world_invite")]
	public List<TeamV2WorldInvite> worldInvites { get; } = new List<TeamV2WorldInvite>();

	[ProtoMember(22, Name = "world_inviting")]
	public bool worldInviting
	{
		get
		{
			return __pbn__worldInviting == true;
		}
		set
		{
			__pbn__worldInviting = value;
		}
	}

	[ProtoMember(17, Name = "change_vote")]
	public uint[] changeVotes { get; set; }

	[ProtoMember(18, Name = "change_target")]
	public TeamV2Target changeTarget { get; set; }

	[ProtoMember(23, Name = "change_vote_time")]
	public long changeVoteTime
	{
		get
		{
			return __pbn__changeVoteTime.GetValueOrDefault();
		}
		set
		{
			__pbn__changeVoteTime = value;
		}
	}

	[ProtoMember(11, Name = "pre_start_time")]
	public long preStartTime
	{
		get
		{
			return __pbn__preStartTime.GetValueOrDefault();
		}
		set
		{
			__pbn__preStartTime = value;
		}
	}

	[ProtoMember(8, Name = "prepare")]
	public uint[] prepares { get; set; }

	[ProtoMember(9, Name = "start_time")]
	public long startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
		}
	}

	[ProtoMember(10, Name = "play")]
	public TeamV2Play play { get; set; }

	[ProtoMember(20, Name = "match_time")]
	public long matchTime
	{
		get
		{
			return __pbn__matchTime.GetValueOrDefault();
		}
		set
		{
			__pbn__matchTime = value;
		}
	}

	[ProtoMember(21, Name = "invite_list")]
	public List<TeamV2InviteHistory> inviteLists { get; } = new List<TeamV2InviteHistory>();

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

	public void SetTyp(CampaignType typ)
	{
		if (!ProtoPoolBase.CheckDefault(in typ))
		{
			this.typ = typ;
		}
	}

	public bool ShouldSerializeTyp()
	{
		return __pbn__typ.HasValue;
	}

	public void ResetTyp()
	{
		__pbn__typ = null;
	}

	public void SetCaptain(uint captain)
	{
		if (!ProtoPoolBase.CheckDefault(captain))
		{
			this.captain = captain;
		}
	}

	public bool ShouldSerializeCaptain()
	{
		return __pbn__captain.HasValue;
	}

	public void ResetCaptain()
	{
		__pbn__captain = null;
	}

	public void SetState(TeamV2State state)
	{
		if (!ProtoPoolBase.CheckDefault(in state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public void SetUrgeTime(long urgeTime)
	{
		if (!ProtoPoolBase.CheckDefault(urgeTime))
		{
			this.urgeTime = urgeTime;
		}
	}

	public bool ShouldSerializeUrgeTime()
	{
		return __pbn__urgeTime.HasValue;
	}

	public void ResetUrgeTime()
	{
		__pbn__urgeTime = null;
	}

	public void SetWorldInviting(bool worldInviting)
	{
		if (!ProtoPoolBase.CheckDefault(worldInviting))
		{
			this.worldInviting = worldInviting;
		}
	}

	public bool ShouldSerializeWorldInviting()
	{
		return __pbn__worldInviting.HasValue;
	}

	public void ResetWorldInviting()
	{
		__pbn__worldInviting = null;
	}

	public void SetChangeVoteTime(long changeVoteTime)
	{
		if (!ProtoPoolBase.CheckDefault(changeVoteTime))
		{
			this.changeVoteTime = changeVoteTime;
		}
	}

	public bool ShouldSerializeChangeVoteTime()
	{
		return __pbn__changeVoteTime.HasValue;
	}

	public void ResetChangeVoteTime()
	{
		__pbn__changeVoteTime = null;
	}

	public void SetPreStartTime(long preStartTime)
	{
		if (!ProtoPoolBase.CheckDefault(preStartTime))
		{
			this.preStartTime = preStartTime;
		}
	}

	public bool ShouldSerializePreStartTime()
	{
		return __pbn__preStartTime.HasValue;
	}

	public void ResetPreStartTime()
	{
		__pbn__preStartTime = null;
	}

	public void SetStartTime(long startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
	}

	public void SetMatchTime(long matchTime)
	{
		if (!ProtoPoolBase.CheckDefault(matchTime))
		{
			this.matchTime = matchTime;
		}
	}

	public bool ShouldSerializeMatchTime()
	{
		return __pbn__matchTime.HasValue;
	}

	public void ResetMatchTime()
	{
		__pbn__matchTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTeamId();
		ResetTyp();
		ResetCaptain();
		foreach (TeamV2Member memberList in memberLists)
		{
			if (memberList != null)
			{
				ProtoFactory.Recycle(memberList);
			}
		}
		memberLists.Clear();
		if (target != null)
		{
			ProtoFactory.Recycle(target);
			target = null;
		}
		if (limit != null)
		{
			ProtoFactory.Recycle(limit);
			limit = null;
		}
		ResetState();
		ResetUrgeTime();
		foreach (TeamV2WorldInvite worldInvite in worldInvites)
		{
			if (worldInvite != null)
			{
				ProtoFactory.Recycle(worldInvite);
			}
		}
		worldInvites.Clear();
		ResetWorldInviting();
		changeVotes = null;
		if (changeTarget != null)
		{
			ProtoFactory.Recycle(changeTarget);
			changeTarget = null;
		}
		ResetChangeVoteTime();
		ResetPreStartTime();
		prepares = null;
		ResetStartTime();
		if (play != null)
		{
			ProtoFactory.Recycle(play);
			play = null;
		}
		ResetMatchTime();
		foreach (TeamV2InviteHistory inviteList in inviteLists)
		{
			if (inviteList != null)
			{
				ProtoFactory.Recycle(inviteList);
			}
		}
		inviteLists.Clear();
	}
}
