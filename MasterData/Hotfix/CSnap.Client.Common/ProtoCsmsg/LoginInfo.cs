using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class LoginInfo : IMessage<LoginInfo>, IMessage, IEquatable<LoginInfo>, IDeepCloneable<LoginInfo>
{
	private static readonly MessageParser<LoginInfo> _parser = new MessageParser<LoginInfo>(() => new LoginInfo());

	private UnknownFieldSet _unknownFields;

	public const int PlatformIdFieldNumber = 2;

	private string platformId_ = "";

	public const int ServerIdFieldNumber = 3;

	private uint serverId_;

	public const int OpenIDFieldNumber = 4;

	private string openID_ = "";

	public const int TokenFieldNumber = 5;

	private string token_ = "";

	public const int SystemFieldNumber = 6;

	private string system_ = "";

	public const int IpFieldNumber = 7;

	private string ip_ = "";

	public const int DeviceFieldNumber = 8;

	private string device_ = "";

	public const int ChannelFieldNumber = 9;

	private string channel_ = "";

	public const int DistinctIdFieldNumber = 10;

	private string distinctId_ = "";

	public const int ClientVersionFieldNumber = 11;

	private long clientVersion_;

	public const int GetuiCidFieldNumber = 12;

	private string getuiCid_ = "";

	public const int SubChannelIdFieldNumber = 13;

	private string subChannelId_ = "";

	public const int ChannelIdFieldNumber = 14;

	private string channelId_ = "";

	public const int MailFieldNumber = 15;

	private string mail_ = "";

	public const int DsVersionFieldNumber = 16;

	private int dsVersion_;

	public const int RegionInfoFieldNumber = 20;

	private RegionInfo regionInfo_;

	public const int ClientLanguageFieldNumber = 21;

	private string clientLanguage_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<LoginInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string PlatformId
	{
		get
		{
			return platformId_;
		}
		set
		{
			platformId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ServerId
	{
		get
		{
			return serverId_;
		}
		set
		{
			serverId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string OpenID
	{
		get
		{
			return openID_;
		}
		set
		{
			openID_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Token
	{
		get
		{
			return token_;
		}
		set
		{
			token_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string System
	{
		get
		{
			return system_;
		}
		set
		{
			system_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Ip
	{
		get
		{
			return ip_;
		}
		set
		{
			ip_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Device
	{
		get
		{
			return device_;
		}
		set
		{
			device_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Channel
	{
		get
		{
			return channel_;
		}
		set
		{
			channel_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DistinctId
	{
		get
		{
			return distinctId_;
		}
		set
		{
			distinctId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long ClientVersion
	{
		get
		{
			return clientVersion_;
		}
		set
		{
			clientVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string GetuiCid
	{
		get
		{
			return getuiCid_;
		}
		set
		{
			getuiCid_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SubChannelId
	{
		get
		{
			return subChannelId_;
		}
		set
		{
			subChannelId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ChannelId
	{
		get
		{
			return channelId_;
		}
		set
		{
			channelId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Mail
	{
		get
		{
			return mail_;
		}
		set
		{
			mail_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DsVersion
	{
		get
		{
			return dsVersion_;
		}
		set
		{
			dsVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RegionInfo RegionInfo
	{
		get
		{
			return regionInfo_;
		}
		set
		{
			regionInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ClientLanguage
	{
		get
		{
			return clientLanguage_;
		}
		set
		{
			clientLanguage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public LoginInfo()
	{
	}

	[DebuggerNonUserCode]
	public LoginInfo(LoginInfo other)
		: this()
	{
		platformId_ = other.platformId_;
		serverId_ = other.serverId_;
		openID_ = other.openID_;
		token_ = other.token_;
		system_ = other.system_;
		ip_ = other.ip_;
		device_ = other.device_;
		channel_ = other.channel_;
		distinctId_ = other.distinctId_;
		clientVersion_ = other.clientVersion_;
		getuiCid_ = other.getuiCid_;
		subChannelId_ = other.subChannelId_;
		channelId_ = other.channelId_;
		mail_ = other.mail_;
		dsVersion_ = other.dsVersion_;
		regionInfo_ = ((other.regionInfo_ != null) ? other.regionInfo_.Clone() : null);
		clientLanguage_ = other.clientLanguage_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public LoginInfo Clone()
	{
		return new LoginInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as LoginInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(LoginInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlatformId != other.PlatformId)
		{
			return false;
		}
		if (ServerId != other.ServerId)
		{
			return false;
		}
		if (OpenID != other.OpenID)
		{
			return false;
		}
		if (Token != other.Token)
		{
			return false;
		}
		if (System != other.System)
		{
			return false;
		}
		if (Ip != other.Ip)
		{
			return false;
		}
		if (Device != other.Device)
		{
			return false;
		}
		if (Channel != other.Channel)
		{
			return false;
		}
		if (DistinctId != other.DistinctId)
		{
			return false;
		}
		if (ClientVersion != other.ClientVersion)
		{
			return false;
		}
		if (GetuiCid != other.GetuiCid)
		{
			return false;
		}
		if (SubChannelId != other.SubChannelId)
		{
			return false;
		}
		if (ChannelId != other.ChannelId)
		{
			return false;
		}
		if (Mail != other.Mail)
		{
			return false;
		}
		if (DsVersion != other.DsVersion)
		{
			return false;
		}
		if (!object.Equals(RegionInfo, other.RegionInfo))
		{
			return false;
		}
		if (ClientLanguage != other.ClientLanguage)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PlatformId.Length != 0)
		{
			num ^= PlatformId.GetHashCode();
		}
		if (ServerId != 0)
		{
			num ^= ServerId.GetHashCode();
		}
		if (OpenID.Length != 0)
		{
			num ^= OpenID.GetHashCode();
		}
		if (Token.Length != 0)
		{
			num ^= Token.GetHashCode();
		}
		if (System.Length != 0)
		{
			num ^= System.GetHashCode();
		}
		if (Ip.Length != 0)
		{
			num ^= Ip.GetHashCode();
		}
		if (Device.Length != 0)
		{
			num ^= Device.GetHashCode();
		}
		if (Channel.Length != 0)
		{
			num ^= Channel.GetHashCode();
		}
		if (DistinctId.Length != 0)
		{
			num ^= DistinctId.GetHashCode();
		}
		if (ClientVersion != 0L)
		{
			num ^= ClientVersion.GetHashCode();
		}
		if (GetuiCid.Length != 0)
		{
			num ^= GetuiCid.GetHashCode();
		}
		if (SubChannelId.Length != 0)
		{
			num ^= SubChannelId.GetHashCode();
		}
		if (ChannelId.Length != 0)
		{
			num ^= ChannelId.GetHashCode();
		}
		if (Mail.Length != 0)
		{
			num ^= Mail.GetHashCode();
		}
		if (DsVersion != 0)
		{
			num ^= DsVersion.GetHashCode();
		}
		if (regionInfo_ != null)
		{
			num ^= RegionInfo.GetHashCode();
		}
		if (ClientLanguage.Length != 0)
		{
			num ^= ClientLanguage.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		if (PlatformId.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(PlatformId);
		}
		if (ServerId != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(ServerId);
		}
		if (OpenID.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(OpenID);
		}
		if (Token.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteString(Token);
		}
		if (System.Length != 0)
		{
			output.WriteRawTag(50);
			output.WriteString(System);
		}
		if (Ip.Length != 0)
		{
			output.WriteRawTag(58);
			output.WriteString(Ip);
		}
		if (Device.Length != 0)
		{
			output.WriteRawTag(66);
			output.WriteString(Device);
		}
		if (Channel.Length != 0)
		{
			output.WriteRawTag(74);
			output.WriteString(Channel);
		}
		if (DistinctId.Length != 0)
		{
			output.WriteRawTag(82);
			output.WriteString(DistinctId);
		}
		if (ClientVersion != 0L)
		{
			output.WriteRawTag(88);
			output.WriteInt64(ClientVersion);
		}
		if (GetuiCid.Length != 0)
		{
			output.WriteRawTag(98);
			output.WriteString(GetuiCid);
		}
		if (SubChannelId.Length != 0)
		{
			output.WriteRawTag(106);
			output.WriteString(SubChannelId);
		}
		if (ChannelId.Length != 0)
		{
			output.WriteRawTag(114);
			output.WriteString(ChannelId);
		}
		if (Mail.Length != 0)
		{
			output.WriteRawTag(122);
			output.WriteString(Mail);
		}
		if (DsVersion != 0)
		{
			output.WriteRawTag(128, 1);
			output.WriteInt32(DsVersion);
		}
		if (regionInfo_ != null)
		{
			output.WriteRawTag(162, 1);
			output.WriteMessage(RegionInfo);
		}
		if (ClientLanguage.Length != 0)
		{
			output.WriteRawTag(170, 1);
			output.WriteString(ClientLanguage);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PlatformId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlatformId);
		}
		if (ServerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ServerId);
		}
		if (OpenID.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OpenID);
		}
		if (Token.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Token);
		}
		if (System.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(System);
		}
		if (Ip.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Ip);
		}
		if (Device.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Device);
		}
		if (Channel.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Channel);
		}
		if (DistinctId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DistinctId);
		}
		if (ClientVersion != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ClientVersion);
		}
		if (GetuiCid.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GetuiCid);
		}
		if (SubChannelId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SubChannelId);
		}
		if (ChannelId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChannelId);
		}
		if (Mail.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Mail);
		}
		if (DsVersion != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DsVersion);
		}
		if (regionInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(RegionInfo);
		}
		if (ClientLanguage.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ClientLanguage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LoginInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlatformId.Length != 0)
		{
			PlatformId = other.PlatformId;
		}
		if (other.ServerId != 0)
		{
			ServerId = other.ServerId;
		}
		if (other.OpenID.Length != 0)
		{
			OpenID = other.OpenID;
		}
		if (other.Token.Length != 0)
		{
			Token = other.Token;
		}
		if (other.System.Length != 0)
		{
			System = other.System;
		}
		if (other.Ip.Length != 0)
		{
			Ip = other.Ip;
		}
		if (other.Device.Length != 0)
		{
			Device = other.Device;
		}
		if (other.Channel.Length != 0)
		{
			Channel = other.Channel;
		}
		if (other.DistinctId.Length != 0)
		{
			DistinctId = other.DistinctId;
		}
		if (other.ClientVersion != 0L)
		{
			ClientVersion = other.ClientVersion;
		}
		if (other.GetuiCid.Length != 0)
		{
			GetuiCid = other.GetuiCid;
		}
		if (other.SubChannelId.Length != 0)
		{
			SubChannelId = other.SubChannelId;
		}
		if (other.ChannelId.Length != 0)
		{
			ChannelId = other.ChannelId;
		}
		if (other.Mail.Length != 0)
		{
			Mail = other.Mail;
		}
		if (other.DsVersion != 0)
		{
			DsVersion = other.DsVersion;
		}
		if (other.regionInfo_ != null)
		{
			if (regionInfo_ == null)
			{
				RegionInfo = new RegionInfo();
			}
			RegionInfo.MergeFrom(other.RegionInfo);
		}
		if (other.ClientLanguage.Length != 0)
		{
			ClientLanguage = other.ClientLanguage;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 18u:
				PlatformId = input.ReadString();
				break;
			case 24u:
				ServerId = input.ReadUInt32();
				break;
			case 34u:
				OpenID = input.ReadString();
				break;
			case 42u:
				Token = input.ReadString();
				break;
			case 50u:
				System = input.ReadString();
				break;
			case 58u:
				Ip = input.ReadString();
				break;
			case 66u:
				Device = input.ReadString();
				break;
			case 74u:
				Channel = input.ReadString();
				break;
			case 82u:
				DistinctId = input.ReadString();
				break;
			case 88u:
				ClientVersion = input.ReadInt64();
				break;
			case 98u:
				GetuiCid = input.ReadString();
				break;
			case 106u:
				SubChannelId = input.ReadString();
				break;
			case 114u:
				ChannelId = input.ReadString();
				break;
			case 122u:
				Mail = input.ReadString();
				break;
			case 128u:
				DsVersion = input.ReadInt32();
				break;
			case 162u:
				if (regionInfo_ == null)
				{
					RegionInfo = new RegionInfo();
				}
				input.ReadMessage(RegionInfo);
				break;
			case 170u:
				ClientLanguage = input.ReadString();
				break;
			}
		}
	}
}
