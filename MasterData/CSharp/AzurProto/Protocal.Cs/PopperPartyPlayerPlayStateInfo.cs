using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PopperPartyPlayerPlayStateInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private PopperPartyPlayerPlayState? __pbn__state;

	private uint? __pbn__playTime;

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

	[ProtoMember(2, Name = "state")]
	[DefaultValue(PopperPartyPlayerPlayState.PpppsInvalid)]
	public PopperPartyPlayerPlayState state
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

	[ProtoMember(3, Name = "play_time")]
	public uint playTime
	{
		get
		{
			return __pbn__playTime.GetValueOrDefault();
		}
		set
		{
			__pbn__playTime = value;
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

	public void SetState(PopperPartyPlayerPlayState state)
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

	public void SetPlayTime(uint playTime)
	{
		if (!ProtoPoolBase.CheckDefault(playTime))
		{
			this.playTime = playTime;
		}
	}

	public bool ShouldSerializePlayTime()
	{
		return __pbn__playTime.HasValue;
	}

	public void ResetPlayTime()
	{
		__pbn__playTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetState();
		ResetPlayTime();
	}
}
