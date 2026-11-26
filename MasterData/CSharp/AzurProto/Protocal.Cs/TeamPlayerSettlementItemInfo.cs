using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamPlayerSettlementItemInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private uint? __pbn__score;

	private uint? __pbn__teamScore;

	private uint? __pbn__curCurrency;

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

	[ProtoMember(2, Name = "score")]
	public uint score
	{
		get
		{
			return __pbn__score.GetValueOrDefault();
		}
		set
		{
			__pbn__score = value;
		}
	}

	[ProtoMember(3, Name = "team_score")]
	public uint teamScore
	{
		get
		{
			return __pbn__teamScore.GetValueOrDefault();
		}
		set
		{
			__pbn__teamScore = value;
		}
	}

	[ProtoMember(4, Name = "pass_rewards")]
	public Rewards passRewards { get; set; }

	[ProtoMember(5, Name = "captain_rewards")]
	public Rewards captainRewards { get; set; }

	[ProtoMember(6, Name = "mvp_rewards")]
	public Rewards mvpRewards { get; set; }

	[ProtoMember(7, Name = "ext_rewards")]
	public Rewards extRewards { get; set; }

	[ProtoMember(11, Name = "cur_currency")]
	public uint curCurrency
	{
		get
		{
			return __pbn__curCurrency.GetValueOrDefault();
		}
		set
		{
			__pbn__curCurrency = value;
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

	public void SetScore(uint score)
	{
		if (!ProtoPoolBase.CheckDefault(score))
		{
			this.score = score;
		}
	}

	public bool ShouldSerializeScore()
	{
		return __pbn__score.HasValue;
	}

	public void ResetScore()
	{
		__pbn__score = null;
	}

	public void SetTeamScore(uint teamScore)
	{
		if (!ProtoPoolBase.CheckDefault(teamScore))
		{
			this.teamScore = teamScore;
		}
	}

	public bool ShouldSerializeTeamScore()
	{
		return __pbn__teamScore.HasValue;
	}

	public void ResetTeamScore()
	{
		__pbn__teamScore = null;
	}

	public void SetCurCurrency(uint curCurrency)
	{
		if (!ProtoPoolBase.CheckDefault(curCurrency))
		{
			this.curCurrency = curCurrency;
		}
	}

	public bool ShouldSerializeCurCurrency()
	{
		return __pbn__curCurrency.HasValue;
	}

	public void ResetCurCurrency()
	{
		__pbn__curCurrency = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetScore();
		ResetTeamScore();
		if (passRewards != null)
		{
			ProtoFactory.Recycle(passRewards);
			passRewards = null;
		}
		if (captainRewards != null)
		{
			ProtoFactory.Recycle(captainRewards);
			captainRewards = null;
		}
		if (mvpRewards != null)
		{
			ProtoFactory.Recycle(mvpRewards);
			mvpRewards = null;
		}
		if (extRewards != null)
		{
			ProtoFactory.Recycle(extRewards);
			extRewards = null;
		}
		ResetCurCurrency();
	}
}
