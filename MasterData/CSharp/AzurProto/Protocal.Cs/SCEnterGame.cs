using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCEnterGame : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__reconnect;

	private int? __pbn__timeZone;

	private uint? __pbn__time;

	private uint? __pbn__timeMsec;

	private uint? __pbn__playerId;

	private string __pbn__serverToken;

	private byte[] __pbn__rc4Key;

	private uint? __pbn__ntfSeq;

	private uint? __pbn__reqSeq;

	private uint? __pbn__lineId;

	private string __pbn__serverId;

	private string __pbn__nodeId;

	private uint? __pbn__globalZoneId;

	[ProtoMember(1, Name = "data")]
	public PlayerData data { get; set; }

	[ProtoMember(2, Name = "reconnect")]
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

	[ProtoMember(3, Name = "time_zone")]
	public int timeZone
	{
		get
		{
			return __pbn__timeZone.GetValueOrDefault();
		}
		set
		{
			__pbn__timeZone = value;
		}
	}

	[ProtoMember(4, Name = "time", DataFormat = DataFormat.FixedSize)]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(5, Name = "time_msec", DataFormat = DataFormat.FixedSize)]
	public uint timeMsec
	{
		get
		{
			return __pbn__timeMsec.GetValueOrDefault();
		}
		set
		{
			__pbn__timeMsec = value;
		}
	}

	[ProtoMember(6, Name = "player_id")]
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

	[ProtoMember(7, Name = "server_token")]
	[DefaultValue("")]
	public string serverToken
	{
		get
		{
			return __pbn__serverToken ?? "";
		}
		set
		{
			__pbn__serverToken = value;
		}
	}

	[ProtoMember(8, Name = "rc4_key")]
	public byte[] rc4Key
	{
		get
		{
			return __pbn__rc4Key;
		}
		set
		{
			__pbn__rc4Key = value;
		}
	}

	[ProtoMember(9, Name = "ntf_seq")]
	public uint ntfSeq
	{
		get
		{
			return __pbn__ntfSeq.GetValueOrDefault();
		}
		set
		{
			__pbn__ntfSeq = value;
		}
	}

	[ProtoMember(10, Name = "req_seq")]
	public uint reqSeq
	{
		get
		{
			return __pbn__reqSeq.GetValueOrDefault();
		}
		set
		{
			__pbn__reqSeq = value;
		}
	}

	[ProtoMember(11, Name = "line_id")]
	public uint lineId
	{
		get
		{
			return __pbn__lineId.GetValueOrDefault();
		}
		set
		{
			__pbn__lineId = value;
		}
	}

	[ProtoMember(12, Name = "server_id")]
	[DefaultValue("")]
	public string serverId
	{
		get
		{
			return __pbn__serverId ?? "";
		}
		set
		{
			__pbn__serverId = value;
		}
	}

	[ProtoMember(13, Name = "node_id")]
	[DefaultValue("")]
	public string nodeId
	{
		get
		{
			return __pbn__nodeId ?? "";
		}
		set
		{
			__pbn__nodeId = value;
		}
	}

	[ProtoMember(14, Name = "global_zone_id")]
	public uint globalZoneId
	{
		get
		{
			return __pbn__globalZoneId.GetValueOrDefault();
		}
		set
		{
			__pbn__globalZoneId = value;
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

	public void SetTimeZone(int timeZone)
	{
		if (!ProtoPoolBase.CheckDefault(timeZone))
		{
			this.timeZone = timeZone;
		}
	}

	public bool ShouldSerializeTimeZone()
	{
		return __pbn__timeZone.HasValue;
	}

	public void ResetTimeZone()
	{
		__pbn__timeZone = null;
	}

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public void SetTimeMsec(uint timeMsec)
	{
		if (!ProtoPoolBase.CheckDefault(timeMsec))
		{
			this.timeMsec = timeMsec;
		}
	}

	public bool ShouldSerializeTimeMsec()
	{
		return __pbn__timeMsec.HasValue;
	}

	public void ResetTimeMsec()
	{
		__pbn__timeMsec = null;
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

	public void SetServerToken(string serverToken)
	{
		if (!ProtoPoolBase.CheckDefault(serverToken))
		{
			this.serverToken = serverToken;
		}
	}

	public bool ShouldSerializeServerToken()
	{
		return __pbn__serverToken != null;
	}

	public void ResetServerToken()
	{
		__pbn__serverToken = null;
	}

	public void SetRc4Key(byte[] rc4Key)
	{
		if (!ProtoPoolBase.CheckDefault(rc4Key))
		{
			this.rc4Key = rc4Key;
		}
	}

	public bool ShouldSerializeRc4Key()
	{
		return __pbn__rc4Key != null;
	}

	public void ResetRc4Key()
	{
		__pbn__rc4Key = null;
	}

	public void SetNtfSeq(uint ntfSeq)
	{
		if (!ProtoPoolBase.CheckDefault(ntfSeq))
		{
			this.ntfSeq = ntfSeq;
		}
	}

	public bool ShouldSerializeNtfSeq()
	{
		return __pbn__ntfSeq.HasValue;
	}

	public void ResetNtfSeq()
	{
		__pbn__ntfSeq = null;
	}

	public void SetReqSeq(uint reqSeq)
	{
		if (!ProtoPoolBase.CheckDefault(reqSeq))
		{
			this.reqSeq = reqSeq;
		}
	}

	public bool ShouldSerializeReqSeq()
	{
		return __pbn__reqSeq.HasValue;
	}

	public void ResetReqSeq()
	{
		__pbn__reqSeq = null;
	}

	public void SetLineId(uint lineId)
	{
		if (!ProtoPoolBase.CheckDefault(lineId))
		{
			this.lineId = lineId;
		}
	}

	public bool ShouldSerializeLineId()
	{
		return __pbn__lineId.HasValue;
	}

	public void ResetLineId()
	{
		__pbn__lineId = null;
	}

	public void SetServerId(string serverId)
	{
		if (!ProtoPoolBase.CheckDefault(serverId))
		{
			this.serverId = serverId;
		}
	}

	public bool ShouldSerializeServerId()
	{
		return __pbn__serverId != null;
	}

	public void ResetServerId()
	{
		__pbn__serverId = null;
	}

	public void SetNodeId(string nodeId)
	{
		if (!ProtoPoolBase.CheckDefault(nodeId))
		{
			this.nodeId = nodeId;
		}
	}

	public bool ShouldSerializeNodeId()
	{
		return __pbn__nodeId != null;
	}

	public void ResetNodeId()
	{
		__pbn__nodeId = null;
	}

	public void SetGlobalZoneId(uint globalZoneId)
	{
		if (!ProtoPoolBase.CheckDefault(globalZoneId))
		{
			this.globalZoneId = globalZoneId;
		}
	}

	public bool ShouldSerializeGlobalZoneId()
	{
		return __pbn__globalZoneId.HasValue;
	}

	public void ResetGlobalZoneId()
	{
		__pbn__globalZoneId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (data != null)
		{
			ProtoFactory.Recycle(data);
			data = null;
		}
		ResetReconnect();
		ResetTimeZone();
		ResetTime();
		ResetTimeMsec();
		ResetPlayerId();
		ResetServerToken();
		ResetRc4Key();
		ResetNtfSeq();
		ResetReqSeq();
		ResetLineId();
		ResetServerId();
		ResetNodeId();
		ResetGlobalZoneId();
	}
}
