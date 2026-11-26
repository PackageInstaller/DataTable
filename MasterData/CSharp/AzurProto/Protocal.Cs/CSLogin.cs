using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSLogin : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__openId;

	private string __pbn__token;

	private string __pbn__appVersion;

	private string __pbn__deviceId;

	private string __pbn__jobName;

	private string __pbn__buildPipe;

	private uint? __pbn__zoneId;

	private string __pbn__serverToken;

	private bool? __pbn__reconnect;

	private string __pbn__gameId;

	private string __pbn__channelCode;

	private string __pbn__appId;

	[ProtoMember(1, Name = "open_id")]
	[DefaultValue("")]
	public string openId
	{
		get
		{
			return __pbn__openId ?? "";
		}
		set
		{
			__pbn__openId = value;
		}
	}

	[ProtoMember(2, Name = "token")]
	[DefaultValue("")]
	public string token
	{
		get
		{
			return __pbn__token ?? "";
		}
		set
		{
			__pbn__token = value;
		}
	}

	[ProtoMember(3, Name = "app_version")]
	[DefaultValue("")]
	public string appVersion
	{
		get
		{
			return __pbn__appVersion ?? "";
		}
		set
		{
			__pbn__appVersion = value;
		}
	}

	[ProtoMember(4, Name = "device_id")]
	[DefaultValue("")]
	public string deviceId
	{
		get
		{
			return __pbn__deviceId ?? "";
		}
		set
		{
			__pbn__deviceId = value;
		}
	}

	[ProtoMember(5, Name = "job_name")]
	[DefaultValue("")]
	public string jobName
	{
		get
		{
			return __pbn__jobName ?? "";
		}
		set
		{
			__pbn__jobName = value;
		}
	}

	[ProtoMember(6, Name = "build_pipe")]
	[DefaultValue("")]
	public string buildPipe
	{
		get
		{
			return __pbn__buildPipe ?? "";
		}
		set
		{
			__pbn__buildPipe = value;
		}
	}

	[ProtoMember(7, Name = "zone_id")]
	public uint zoneId
	{
		get
		{
			return __pbn__zoneId.GetValueOrDefault();
		}
		set
		{
			__pbn__zoneId = value;
		}
	}

	[ProtoMember(8, Name = "server_token")]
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

	[ProtoMember(9, Name = "reconnect")]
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

	[ProtoMember(10, Name = "game_id")]
	[DefaultValue("")]
	public string gameId
	{
		get
		{
			return __pbn__gameId ?? "";
		}
		set
		{
			__pbn__gameId = value;
		}
	}

	[ProtoMember(11, Name = "channel_code")]
	[DefaultValue("")]
	public string channelCode
	{
		get
		{
			return __pbn__channelCode ?? "";
		}
		set
		{
			__pbn__channelCode = value;
		}
	}

	[ProtoMember(12, Name = "app_id")]
	[DefaultValue("")]
	public string appId
	{
		get
		{
			return __pbn__appId ?? "";
		}
		set
		{
			__pbn__appId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOpenId(string openId)
	{
		if (!ProtoPoolBase.CheckDefault(openId))
		{
			this.openId = openId;
		}
	}

	public bool ShouldSerializeOpenId()
	{
		return __pbn__openId != null;
	}

	public void ResetOpenId()
	{
		__pbn__openId = null;
	}

	public void SetToken(string token)
	{
		if (!ProtoPoolBase.CheckDefault(token))
		{
			this.token = token;
		}
	}

	public bool ShouldSerializeToken()
	{
		return __pbn__token != null;
	}

	public void ResetToken()
	{
		__pbn__token = null;
	}

	public void SetAppVersion(string appVersion)
	{
		if (!ProtoPoolBase.CheckDefault(appVersion))
		{
			this.appVersion = appVersion;
		}
	}

	public bool ShouldSerializeAppVersion()
	{
		return __pbn__appVersion != null;
	}

	public void ResetAppVersion()
	{
		__pbn__appVersion = null;
	}

	public void SetDeviceId(string deviceId)
	{
		if (!ProtoPoolBase.CheckDefault(deviceId))
		{
			this.deviceId = deviceId;
		}
	}

	public bool ShouldSerializeDeviceId()
	{
		return __pbn__deviceId != null;
	}

	public void ResetDeviceId()
	{
		__pbn__deviceId = null;
	}

	public void SetJobName(string jobName)
	{
		if (!ProtoPoolBase.CheckDefault(jobName))
		{
			this.jobName = jobName;
		}
	}

	public bool ShouldSerializeJobName()
	{
		return __pbn__jobName != null;
	}

	public void ResetJobName()
	{
		__pbn__jobName = null;
	}

	public void SetBuildPipe(string buildPipe)
	{
		if (!ProtoPoolBase.CheckDefault(buildPipe))
		{
			this.buildPipe = buildPipe;
		}
	}

	public bool ShouldSerializeBuildPipe()
	{
		return __pbn__buildPipe != null;
	}

	public void ResetBuildPipe()
	{
		__pbn__buildPipe = null;
	}

	public void SetZoneId(uint zoneId)
	{
		if (!ProtoPoolBase.CheckDefault(zoneId))
		{
			this.zoneId = zoneId;
		}
	}

	public bool ShouldSerializeZoneId()
	{
		return __pbn__zoneId.HasValue;
	}

	public void ResetZoneId()
	{
		__pbn__zoneId = null;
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

	public void SetGameId(string gameId)
	{
		if (!ProtoPoolBase.CheckDefault(gameId))
		{
			this.gameId = gameId;
		}
	}

	public bool ShouldSerializeGameId()
	{
		return __pbn__gameId != null;
	}

	public void ResetGameId()
	{
		__pbn__gameId = null;
	}

	public void SetChannelCode(string channelCode)
	{
		if (!ProtoPoolBase.CheckDefault(channelCode))
		{
			this.channelCode = channelCode;
		}
	}

	public bool ShouldSerializeChannelCode()
	{
		return __pbn__channelCode != null;
	}

	public void ResetChannelCode()
	{
		__pbn__channelCode = null;
	}

	public void SetAppId(string appId)
	{
		if (!ProtoPoolBase.CheckDefault(appId))
		{
			this.appId = appId;
		}
	}

	public bool ShouldSerializeAppId()
	{
		return __pbn__appId != null;
	}

	public void ResetAppId()
	{
		__pbn__appId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOpenId();
		ResetToken();
		ResetAppVersion();
		ResetDeviceId();
		ResetJobName();
		ResetBuildPipe();
		ResetZoneId();
		ResetServerToken();
		ResetReconnect();
		ResetGameId();
		ResetChannelCode();
		ResetAppId();
	}
}
