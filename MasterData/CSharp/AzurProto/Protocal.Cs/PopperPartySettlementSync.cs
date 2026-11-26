using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PopperPartySettlementSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__score;

	private bool? __pbn__scoreLimit;

	private uint? __pbn__coin;

	private bool? __pbn__coinLimit;

	private PopperPartyState? __pbn__state;

	[ProtoMember(1, Name = "player_list")]
	public List<PopperPartyPlayerPlayStateInfo> playerLists { get; } = new List<PopperPartyPlayerPlayStateInfo>();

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

	[ProtoMember(5, Name = "score_limit")]
	public bool scoreLimit
	{
		get
		{
			return __pbn__scoreLimit == true;
		}
		set
		{
			__pbn__scoreLimit = value;
		}
	}

	[ProtoMember(3, Name = "coin")]
	public uint coin
	{
		get
		{
			return __pbn__coin.GetValueOrDefault();
		}
		set
		{
			__pbn__coin = value;
		}
	}

	[ProtoMember(6, Name = "coin_limit")]
	public bool coinLimit
	{
		get
		{
			return __pbn__coinLimit == true;
		}
		set
		{
			__pbn__coinLimit = value;
		}
	}

	[ProtoMember(4, Name = "state")]
	[DefaultValue(PopperPartyState.PpcsNone)]
	public PopperPartyState state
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

	[ProtoMember(7, Name = "reward")]
	public Rewards reward { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetScoreLimit(bool scoreLimit)
	{
		if (!ProtoPoolBase.CheckDefault(scoreLimit))
		{
			this.scoreLimit = scoreLimit;
		}
	}

	public bool ShouldSerializeScoreLimit()
	{
		return __pbn__scoreLimit.HasValue;
	}

	public void ResetScoreLimit()
	{
		__pbn__scoreLimit = null;
	}

	public void SetCoin(uint coin)
	{
		if (!ProtoPoolBase.CheckDefault(coin))
		{
			this.coin = coin;
		}
	}

	public bool ShouldSerializeCoin()
	{
		return __pbn__coin.HasValue;
	}

	public void ResetCoin()
	{
		__pbn__coin = null;
	}

	public void SetCoinLimit(bool coinLimit)
	{
		if (!ProtoPoolBase.CheckDefault(coinLimit))
		{
			this.coinLimit = coinLimit;
		}
	}

	public bool ShouldSerializeCoinLimit()
	{
		return __pbn__coinLimit.HasValue;
	}

	public void ResetCoinLimit()
	{
		__pbn__coinLimit = null;
	}

	public void SetState(PopperPartyState state)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PopperPartyPlayerPlayStateInfo playerList in playerLists)
		{
			if (playerList != null)
			{
				ProtoFactory.Recycle(playerList);
			}
		}
		playerLists.Clear();
		ResetScore();
		ResetScoreLimit();
		ResetCoin();
		ResetCoinLimit();
		ResetState();
		if (reward != null)
		{
			ProtoFactory.Recycle(reward);
			reward = null;
		}
	}
}
