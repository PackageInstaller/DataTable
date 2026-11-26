using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSEnterGame : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__openId;

	private string __pbn__token;

	private string __pbn__channelCode;

	private string __pbn__appId;

	private string __pbn__serverToken;

	private bool? __pbn__reconnect;

	private uint? __pbn__platform;

	private uint? __pbn__queueTime;

	private string __pbn__deviceId;

	private string __pbn__model;

	private string __pbn__osVersion;

	private string __pbn__network;

	private string __pbn__mac;

	private uint? __pbn__tourIndicator;

	private uint? __pbn__channelId;

	private string __pbn__appVersion;

	private string __pbn__ip;

	private string __pbn__platformStr;

	private string __pbn__gameId;

	private uint? __pbn__deviceType;

	private bool? __pbn__newRole;

	private uint? __pbn__ntfSeq;

	private string __pbn__initTraceId;

	private string __pbn__previousTraceId;

	private string __pbn__currentTraceId;

	private uint? __pbn__deviceGrade;

	private string __pbn__jobName;

	private uint? __pbn__zoneId;

	private uint? __pbn__osType;

	private string __pbn__buildPipe;

	private string __pbn__subChannel;

	private string __pbn__sessionId;

	private string __pbn__extra;

	private string __pbn__passId;

	private string __pbn__branch;

	private string __pbn__platformAccountId;

	private string __pbn__platformOnlineId;

	private uint? __pbn__platformType;

	private uint? __pbn__cryptoVersion;

	private byte[] __pbn__clientPublicKey;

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

	[ProtoMember(3, Name = "channel_code")]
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

	[ProtoMember(4, Name = "app_id")]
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

	[ProtoMember(5, Name = "server_token")]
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

	[ProtoMember(6, Name = "reconnect")]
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

	[ProtoMember(7, Name = "switch_info")]
	public SwitchSvrInfo switchInfo { get; set; }

	[ProtoMember(8, Name = "platform")]
	public uint platform
	{
		get
		{
			return __pbn__platform.GetValueOrDefault();
		}
		set
		{
			__pbn__platform = value;
		}
	}

	[ProtoMember(9, Name = "queue_time")]
	public uint queueTime
	{
		get
		{
			return __pbn__queueTime.GetValueOrDefault();
		}
		set
		{
			__pbn__queueTime = value;
		}
	}

	[ProtoMember(10, Name = "device_id")]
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

	[ProtoMember(11, Name = "model")]
	[DefaultValue("")]
	public string model
	{
		get
		{
			return __pbn__model ?? "";
		}
		set
		{
			__pbn__model = value;
		}
	}

	[ProtoMember(12, Name = "os_version")]
	[DefaultValue("")]
	public string osVersion
	{
		get
		{
			return __pbn__osVersion ?? "";
		}
		set
		{
			__pbn__osVersion = value;
		}
	}

	[ProtoMember(13, Name = "network")]
	[DefaultValue("")]
	public string network
	{
		get
		{
			return __pbn__network ?? "";
		}
		set
		{
			__pbn__network = value;
		}
	}

	[ProtoMember(14, Name = "mac")]
	[DefaultValue("")]
	public string mac
	{
		get
		{
			return __pbn__mac ?? "";
		}
		set
		{
			__pbn__mac = value;
		}
	}

	[ProtoMember(15, Name = "tour_indicator")]
	public uint tourIndicator
	{
		get
		{
			return __pbn__tourIndicator.GetValueOrDefault();
		}
		set
		{
			__pbn__tourIndicator = value;
		}
	}

	[ProtoMember(16, Name = "channel_id")]
	public uint channelId
	{
		get
		{
			return __pbn__channelId.GetValueOrDefault();
		}
		set
		{
			__pbn__channelId = value;
		}
	}

	[ProtoMember(17, Name = "app_version")]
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

	[ProtoMember(18, Name = "ip")]
	[DefaultValue("")]
	public string ip
	{
		get
		{
			return __pbn__ip ?? "";
		}
		set
		{
			__pbn__ip = value;
		}
	}

	[ProtoMember(19, Name = "platform_str")]
	[DefaultValue("")]
	public string platformStr
	{
		get
		{
			return __pbn__platformStr ?? "";
		}
		set
		{
			__pbn__platformStr = value;
		}
	}

	[ProtoMember(20, Name = "game_id")]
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

	[ProtoMember(21, Name = "device_type")]
	public uint deviceType
	{
		get
		{
			return __pbn__deviceType.GetValueOrDefault();
		}
		set
		{
			__pbn__deviceType = value;
		}
	}

	[ProtoMember(22, Name = "new_role")]
	public bool newRole
	{
		get
		{
			return __pbn__newRole == true;
		}
		set
		{
			__pbn__newRole = value;
		}
	}

	[ProtoMember(23, Name = "ntf_seq")]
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

	[ProtoMember(24, Name = "init_trace_id")]
	[DefaultValue("")]
	public string initTraceId
	{
		get
		{
			return __pbn__initTraceId ?? "";
		}
		set
		{
			__pbn__initTraceId = value;
		}
	}

	[ProtoMember(25, Name = "previous_trace_id")]
	[DefaultValue("")]
	public string previousTraceId
	{
		get
		{
			return __pbn__previousTraceId ?? "";
		}
		set
		{
			__pbn__previousTraceId = value;
		}
	}

	[ProtoMember(26, Name = "current_trace_id")]
	[DefaultValue("")]
	public string currentTraceId
	{
		get
		{
			return __pbn__currentTraceId ?? "";
		}
		set
		{
			__pbn__currentTraceId = value;
		}
	}

	[ProtoMember(27, Name = "device_grade")]
	public uint deviceGrade
	{
		get
		{
			return __pbn__deviceGrade.GetValueOrDefault();
		}
		set
		{
			__pbn__deviceGrade = value;
		}
	}

	[ProtoMember(28, Name = "job_name")]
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

	[ProtoMember(29, Name = "zone_id")]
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

	[ProtoMember(30, Name = "os_type")]
	public uint osType
	{
		get
		{
			return __pbn__osType.GetValueOrDefault();
		}
		set
		{
			__pbn__osType = value;
		}
	}

	[ProtoMember(31, Name = "build_pipe")]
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

	[ProtoMember(32, Name = "sub_channel")]
	[DefaultValue("")]
	public string subChannel
	{
		get
		{
			return __pbn__subChannel ?? "";
		}
		set
		{
			__pbn__subChannel = value;
		}
	}

	[ProtoMember(33, Name = "session_id")]
	[DefaultValue("")]
	public string sessionId
	{
		get
		{
			return __pbn__sessionId ?? "";
		}
		set
		{
			__pbn__sessionId = value;
		}
	}

	[ProtoMember(34, Name = "created_players")]
	public uint[] createdPlayers { get; set; }

	[ProtoMember(35, Name = "extra")]
	[DefaultValue("")]
	public string extra
	{
		get
		{
			return __pbn__extra ?? "";
		}
		set
		{
			__pbn__extra = value;
		}
	}

	[ProtoMember(36, Name = "pass_id")]
	[DefaultValue("")]
	public string passId
	{
		get
		{
			return __pbn__passId ?? "";
		}
		set
		{
			__pbn__passId = value;
		}
	}

	[ProtoMember(37, Name = "branch")]
	[DefaultValue("")]
	public string branch
	{
		get
		{
			return __pbn__branch ?? "";
		}
		set
		{
			__pbn__branch = value;
		}
	}

	[ProtoMember(38, Name = "platform_account_id")]
	[DefaultValue("")]
	public string platformAccountId
	{
		get
		{
			return __pbn__platformAccountId ?? "";
		}
		set
		{
			__pbn__platformAccountId = value;
		}
	}

	[ProtoMember(39, Name = "platform_online_id")]
	[DefaultValue("")]
	public string platformOnlineId
	{
		get
		{
			return __pbn__platformOnlineId ?? "";
		}
		set
		{
			__pbn__platformOnlineId = value;
		}
	}

	[ProtoMember(40, Name = "platform_type")]
	public uint platformType
	{
		get
		{
			return __pbn__platformType.GetValueOrDefault();
		}
		set
		{
			__pbn__platformType = value;
		}
	}

	[ProtoMember(41, Name = "crypto_version")]
	public uint cryptoVersion
	{
		get
		{
			return __pbn__cryptoVersion.GetValueOrDefault();
		}
		set
		{
			__pbn__cryptoVersion = value;
		}
	}

	[ProtoMember(43, Name = "client_public_key")]
	public byte[] clientPublicKey
	{
		get
		{
			return __pbn__clientPublicKey;
		}
		set
		{
			__pbn__clientPublicKey = value;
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

	public void SetPlatform(uint platform)
	{
		if (!ProtoPoolBase.CheckDefault(platform))
		{
			this.platform = platform;
		}
	}

	public bool ShouldSerializePlatform()
	{
		return __pbn__platform.HasValue;
	}

	public void ResetPlatform()
	{
		__pbn__platform = null;
	}

	public void SetQueueTime(uint queueTime)
	{
		if (!ProtoPoolBase.CheckDefault(queueTime))
		{
			this.queueTime = queueTime;
		}
	}

	public bool ShouldSerializeQueueTime()
	{
		return __pbn__queueTime.HasValue;
	}

	public void ResetQueueTime()
	{
		__pbn__queueTime = null;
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

	public void SetModel(string model)
	{
		if (!ProtoPoolBase.CheckDefault(model))
		{
			this.model = model;
		}
	}

	public bool ShouldSerializeModel()
	{
		return __pbn__model != null;
	}

	public void ResetModel()
	{
		__pbn__model = null;
	}

	public void SetOsVersion(string osVersion)
	{
		if (!ProtoPoolBase.CheckDefault(osVersion))
		{
			this.osVersion = osVersion;
		}
	}

	public bool ShouldSerializeOsVersion()
	{
		return __pbn__osVersion != null;
	}

	public void ResetOsVersion()
	{
		__pbn__osVersion = null;
	}

	public void SetNetwork(string network)
	{
		if (!ProtoPoolBase.CheckDefault(network))
		{
			this.network = network;
		}
	}

	public bool ShouldSerializeNetwork()
	{
		return __pbn__network != null;
	}

	public void ResetNetwork()
	{
		__pbn__network = null;
	}

	public void SetMac(string mac)
	{
		if (!ProtoPoolBase.CheckDefault(mac))
		{
			this.mac = mac;
		}
	}

	public bool ShouldSerializeMac()
	{
		return __pbn__mac != null;
	}

	public void ResetMac()
	{
		__pbn__mac = null;
	}

	public void SetTourIndicator(uint tourIndicator)
	{
		if (!ProtoPoolBase.CheckDefault(tourIndicator))
		{
			this.tourIndicator = tourIndicator;
		}
	}

	public bool ShouldSerializeTourIndicator()
	{
		return __pbn__tourIndicator.HasValue;
	}

	public void ResetTourIndicator()
	{
		__pbn__tourIndicator = null;
	}

	public void SetChannelId(uint channelId)
	{
		if (!ProtoPoolBase.CheckDefault(channelId))
		{
			this.channelId = channelId;
		}
	}

	public bool ShouldSerializeChannelId()
	{
		return __pbn__channelId.HasValue;
	}

	public void ResetChannelId()
	{
		__pbn__channelId = null;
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

	public void SetIp(string ip)
	{
		if (!ProtoPoolBase.CheckDefault(ip))
		{
			this.ip = ip;
		}
	}

	public bool ShouldSerializeIp()
	{
		return __pbn__ip != null;
	}

	public void ResetIp()
	{
		__pbn__ip = null;
	}

	public void SetPlatformStr(string platformStr)
	{
		if (!ProtoPoolBase.CheckDefault(platformStr))
		{
			this.platformStr = platformStr;
		}
	}

	public bool ShouldSerializePlatformStr()
	{
		return __pbn__platformStr != null;
	}

	public void ResetPlatformStr()
	{
		__pbn__platformStr = null;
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

	public void SetDeviceType(uint deviceType)
	{
		if (!ProtoPoolBase.CheckDefault(deviceType))
		{
			this.deviceType = deviceType;
		}
	}

	public bool ShouldSerializeDeviceType()
	{
		return __pbn__deviceType.HasValue;
	}

	public void ResetDeviceType()
	{
		__pbn__deviceType = null;
	}

	public void SetNewRole(bool newRole)
	{
		if (!ProtoPoolBase.CheckDefault(newRole))
		{
			this.newRole = newRole;
		}
	}

	public bool ShouldSerializeNewRole()
	{
		return __pbn__newRole.HasValue;
	}

	public void ResetNewRole()
	{
		__pbn__newRole = null;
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

	public void SetInitTraceId(string initTraceId)
	{
		if (!ProtoPoolBase.CheckDefault(initTraceId))
		{
			this.initTraceId = initTraceId;
		}
	}

	public bool ShouldSerializeInitTraceId()
	{
		return __pbn__initTraceId != null;
	}

	public void ResetInitTraceId()
	{
		__pbn__initTraceId = null;
	}

	public void SetPreviousTraceId(string previousTraceId)
	{
		if (!ProtoPoolBase.CheckDefault(previousTraceId))
		{
			this.previousTraceId = previousTraceId;
		}
	}

	public bool ShouldSerializePreviousTraceId()
	{
		return __pbn__previousTraceId != null;
	}

	public void ResetPreviousTraceId()
	{
		__pbn__previousTraceId = null;
	}

	public void SetCurrentTraceId(string currentTraceId)
	{
		if (!ProtoPoolBase.CheckDefault(currentTraceId))
		{
			this.currentTraceId = currentTraceId;
		}
	}

	public bool ShouldSerializeCurrentTraceId()
	{
		return __pbn__currentTraceId != null;
	}

	public void ResetCurrentTraceId()
	{
		__pbn__currentTraceId = null;
	}

	public void SetDeviceGrade(uint deviceGrade)
	{
		if (!ProtoPoolBase.CheckDefault(deviceGrade))
		{
			this.deviceGrade = deviceGrade;
		}
	}

	public bool ShouldSerializeDeviceGrade()
	{
		return __pbn__deviceGrade.HasValue;
	}

	public void ResetDeviceGrade()
	{
		__pbn__deviceGrade = null;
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

	public void SetOsType(uint osType)
	{
		if (!ProtoPoolBase.CheckDefault(osType))
		{
			this.osType = osType;
		}
	}

	public bool ShouldSerializeOsType()
	{
		return __pbn__osType.HasValue;
	}

	public void ResetOsType()
	{
		__pbn__osType = null;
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

	public void SetSubChannel(string subChannel)
	{
		if (!ProtoPoolBase.CheckDefault(subChannel))
		{
			this.subChannel = subChannel;
		}
	}

	public bool ShouldSerializeSubChannel()
	{
		return __pbn__subChannel != null;
	}

	public void ResetSubChannel()
	{
		__pbn__subChannel = null;
	}

	public void SetSessionId(string sessionId)
	{
		if (!ProtoPoolBase.CheckDefault(sessionId))
		{
			this.sessionId = sessionId;
		}
	}

	public bool ShouldSerializeSessionId()
	{
		return __pbn__sessionId != null;
	}

	public void ResetSessionId()
	{
		__pbn__sessionId = null;
	}

	public void SetExtra(string extra)
	{
		if (!ProtoPoolBase.CheckDefault(extra))
		{
			this.extra = extra;
		}
	}

	public bool ShouldSerializeExtra()
	{
		return __pbn__extra != null;
	}

	public void ResetExtra()
	{
		__pbn__extra = null;
	}

	public void SetPassId(string passId)
	{
		if (!ProtoPoolBase.CheckDefault(passId))
		{
			this.passId = passId;
		}
	}

	public bool ShouldSerializePassId()
	{
		return __pbn__passId != null;
	}

	public void ResetPassId()
	{
		__pbn__passId = null;
	}

	public void SetBranch(string branch)
	{
		if (!ProtoPoolBase.CheckDefault(branch))
		{
			this.branch = branch;
		}
	}

	public bool ShouldSerializeBranch()
	{
		return __pbn__branch != null;
	}

	public void ResetBranch()
	{
		__pbn__branch = null;
	}

	public void SetPlatformAccountId(string platformAccountId)
	{
		if (!ProtoPoolBase.CheckDefault(platformAccountId))
		{
			this.platformAccountId = platformAccountId;
		}
	}

	public bool ShouldSerializePlatformAccountId()
	{
		return __pbn__platformAccountId != null;
	}

	public void ResetPlatformAccountId()
	{
		__pbn__platformAccountId = null;
	}

	public void SetPlatformOnlineId(string platformOnlineId)
	{
		if (!ProtoPoolBase.CheckDefault(platformOnlineId))
		{
			this.platformOnlineId = platformOnlineId;
		}
	}

	public bool ShouldSerializePlatformOnlineId()
	{
		return __pbn__platformOnlineId != null;
	}

	public void ResetPlatformOnlineId()
	{
		__pbn__platformOnlineId = null;
	}

	public void SetPlatformType(uint platformType)
	{
		if (!ProtoPoolBase.CheckDefault(platformType))
		{
			this.platformType = platformType;
		}
	}

	public bool ShouldSerializePlatformType()
	{
		return __pbn__platformType.HasValue;
	}

	public void ResetPlatformType()
	{
		__pbn__platformType = null;
	}

	public void SetCryptoVersion(uint cryptoVersion)
	{
		if (!ProtoPoolBase.CheckDefault(cryptoVersion))
		{
			this.cryptoVersion = cryptoVersion;
		}
	}

	public bool ShouldSerializeCryptoVersion()
	{
		return __pbn__cryptoVersion.HasValue;
	}

	public void ResetCryptoVersion()
	{
		__pbn__cryptoVersion = null;
	}

	public void SetClientPublicKey(byte[] clientPublicKey)
	{
		if (!ProtoPoolBase.CheckDefault(clientPublicKey))
		{
			this.clientPublicKey = clientPublicKey;
		}
	}

	public bool ShouldSerializeClientPublicKey()
	{
		return __pbn__clientPublicKey != null;
	}

	public void ResetClientPublicKey()
	{
		__pbn__clientPublicKey = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOpenId();
		ResetToken();
		ResetChannelCode();
		ResetAppId();
		ResetServerToken();
		ResetReconnect();
		if (switchInfo != null)
		{
			ProtoFactory.Recycle(switchInfo);
			switchInfo = null;
		}
		ResetPlatform();
		ResetQueueTime();
		ResetDeviceId();
		ResetModel();
		ResetOsVersion();
		ResetNetwork();
		ResetMac();
		ResetTourIndicator();
		ResetChannelId();
		ResetAppVersion();
		ResetIp();
		ResetPlatformStr();
		ResetGameId();
		ResetDeviceType();
		ResetNewRole();
		ResetNtfSeq();
		ResetInitTraceId();
		ResetPreviousTraceId();
		ResetCurrentTraceId();
		ResetDeviceGrade();
		ResetJobName();
		ResetZoneId();
		ResetOsType();
		ResetBuildPipe();
		ResetSubChannel();
		ResetSessionId();
		createdPlayers = null;
		ResetExtra();
		ResetPassId();
		ResetBranch();
		ResetPlatformAccountId();
		ResetPlatformOnlineId();
		ResetPlatformType();
		ResetCryptoVersion();
		ResetClientPublicKey();
	}
}
