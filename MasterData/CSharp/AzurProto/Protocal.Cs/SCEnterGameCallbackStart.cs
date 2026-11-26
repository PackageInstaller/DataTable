using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCEnterGameCallbackStart : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__reconnect;

	private uint? __pbn__playerId;

	private uint? __pbn__crcRandIndex;

	private ulong? __pbn__serverTime;

	private ulong? __pbn__timeOffset;

	[ProtoMember(1, Name = "reconnect")]
	public bool reconnect
	{
		get
		{
			return __pbn__reconnect == true;
		}
		set
		{
			__pbn__reconnect = value;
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

	[ProtoMember(3, Name = "crc_rand_index")]
	public uint crcRandIndex
	{
		get
		{
			return __pbn__crcRandIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__crcRandIndex = value;
		}
	}

	[ProtoMember(4, Name = "server_time")]
	public ulong serverTime
	{
		get
		{
			return __pbn__serverTime.GetValueOrDefault();
		}
		set
		{
			__pbn__serverTime = value;
		}
	}

	[ProtoMember(5, Name = "time_offset")]
	public ulong timeOffset
	{
		get
		{
			return __pbn__timeOffset.GetValueOrDefault();
		}
		set
		{
			__pbn__timeOffset = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetReconnect(bool reconnect)
	{
		if (!ProtoPoolBase.CheckDefault(reconnect))
		{
			this.reconnect = reconnect;
		}
	}

	public bool ShouldSerializeReconnect()
	{
		return __pbn__reconnect.HasValue;
	}

	public void ResetReconnect()
	{
		__pbn__reconnect = null;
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

	public void SetCrcRandIndex(uint crcRandIndex)
	{
		if (!ProtoPoolBase.CheckDefault(crcRandIndex))
		{
			this.crcRandIndex = crcRandIndex;
		}
	}

	public bool ShouldSerializeCrcRandIndex()
	{
		return __pbn__crcRandIndex.HasValue;
	}

	public void ResetCrcRandIndex()
	{
		__pbn__crcRandIndex = null;
	}

	public void SetServerTime(ulong serverTime)
	{
		if (!ProtoPoolBase.CheckDefault(serverTime))
		{
			this.serverTime = serverTime;
		}
	}

	public bool ShouldSerializeServerTime()
	{
		return __pbn__serverTime.HasValue;
	}

	public void ResetServerTime()
	{
		__pbn__serverTime = null;
	}

	public void SetTimeOffset(ulong timeOffset)
	{
		if (!ProtoPoolBase.CheckDefault(timeOffset))
		{
			this.timeOffset = timeOffset;
		}
	}

	public bool ShouldSerializeTimeOffset()
	{
		return __pbn__timeOffset.HasValue;
	}

	public void ResetTimeOffset()
	{
		__pbn__timeOffset = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetReconnect();
		ResetPlayerId();
		ResetCrcRandIndex();
		ResetServerTime();
		ResetTimeOffset();
	}
}
