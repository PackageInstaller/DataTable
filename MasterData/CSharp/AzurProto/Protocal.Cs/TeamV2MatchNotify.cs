using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2MatchNotify : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private CampaignType? __pbn__typ;

	private uint? __pbn__dungeonSystemId;

	private long? __pbn__matchTime;

	private bool? __pbn__succeed;

	private TeamV2MatchUpdateReason? __pbn__reason;

	[ProtoMember(1, Name = "typ")]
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

	[ProtoMember(2, Name = "dungeon_system_id")]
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

	[ProtoMember(3, Name = "match_time")]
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

	[ProtoMember(4, Name = "succeed")]
	public bool succeed
	{
		get
		{
			return __pbn__succeed == true;
		}
		set
		{
			__pbn__succeed = value;
		}
	}

	[ProtoMember(5, Name = "reason")]
	[DefaultValue(TeamV2MatchUpdateReason.T2mrNone)]
	public TeamV2MatchUpdateReason reason
	{
		get
		{
			return __pbn__reason.GetValueOrDefault();
		}
		set
		{
			__pbn__reason = value;
		}
	}

	[ProtoMember(6, Name = "match")]
	public TeamV2Match match { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetSucceed(bool succeed)
	{
		if (!ProtoPoolBase.CheckDefault(succeed))
		{
			this.succeed = succeed;
		}
	}

	public bool ShouldSerializeSucceed()
	{
		return __pbn__succeed.HasValue;
	}

	public void ResetSucceed()
	{
		__pbn__succeed = null;
	}

	public void SetReason(TeamV2MatchUpdateReason reason)
	{
		if (!ProtoPoolBase.CheckDefault(in reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason.HasValue;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTyp();
		ResetDungeonSystemId();
		ResetMatchTime();
		ResetSucceed();
		ResetReason();
		if (match != null)
		{
			ProtoFactory.Recycle(match);
			match = null;
		}
	}
}
