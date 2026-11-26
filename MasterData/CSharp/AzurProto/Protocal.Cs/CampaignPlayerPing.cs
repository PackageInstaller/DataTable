using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CampaignPlayerPing : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private uint? __pbn__ping;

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

	[ProtoMember(2, Name = "ping")]
	public uint ping
	{
		get
		{
			return __pbn__ping.GetValueOrDefault();
		}
		set
		{
			__pbn__ping = value;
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

	public void SetPing(uint ping)
	{
		if (!ProtoPoolBase.CheckDefault(ping))
		{
			this.ping = ping;
		}
	}

	public bool ShouldSerializePing()
	{
		return __pbn__ping.HasValue;
	}

	public void ResetPing()
	{
		__pbn__ping = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetPing();
	}
}
