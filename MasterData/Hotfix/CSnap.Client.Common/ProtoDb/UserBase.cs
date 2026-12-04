using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserBase : IMessage<UserBase>, IMessage, IEquatable<UserBase>, IDeepCloneable<UserBase>
{
	private static readonly MessageParser<UserBase> _parser = new MessageParser<UserBase>(() => new UserBase());

	private UnknownFieldSet _unknownFields;

	public const int AccountFieldNumber = 1;

	private string account_ = "";

	public const int ChannelFieldNumber = 2;

	private string channel_ = "";

	public const int UserIdFieldNumber = 3;

	private uint userId_;

	public const int UserNameFieldNumber = 4;

	private string userName_ = "";

	public const int ServerIdFieldNumber = 5;

	private int serverId_;

	public const int ServerNameFieldNumber = 6;

	private string serverName_ = "";

	public const int LevelFieldNumber = 7;

	private int level_;

	public const int CreateTimeFieldNumber = 8;

	private long createTime_;

	public const int LastLoginTimeFieldNumber = 9;

	private long lastLoginTime_;

	public const int LastLogoutTimeFieldNumber = 10;

	private long lastLogoutTime_;

	public const int LastDailyResetTimeFieldNumber = 11;

	private long lastDailyResetTime_;

	public const int BaseDataFieldNumber = 12;

	private UserBaseData baseData_;

	[DebuggerNonUserCode]
	public static MessageParser<UserBase> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserBaseReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Account
	{
		get
		{
			return account_;
		}
		set
		{
			account_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserName
	{
		get
		{
			return userName_;
		}
		set
		{
			userName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ServerId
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
	public string ServerName
	{
		get
		{
			return serverName_;
		}
		set
		{
			serverName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CreateTime
	{
		get
		{
			return createTime_;
		}
		set
		{
			createTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastLoginTime
	{
		get
		{
			return lastLoginTime_;
		}
		set
		{
			lastLoginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastLogoutTime
	{
		get
		{
			return lastLogoutTime_;
		}
		set
		{
			lastLogoutTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastDailyResetTime
	{
		get
		{
			return lastDailyResetTime_;
		}
		set
		{
			lastDailyResetTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserBaseData BaseData
	{
		get
		{
			return baseData_;
		}
		set
		{
			baseData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserBase()
	{
	}

	[DebuggerNonUserCode]
	public UserBase(UserBase other)
		: this()
	{
		account_ = other.account_;
		channel_ = other.channel_;
		userId_ = other.userId_;
		userName_ = other.userName_;
		serverId_ = other.serverId_;
		serverName_ = other.serverName_;
		level_ = other.level_;
		createTime_ = other.createTime_;
		lastLoginTime_ = other.lastLoginTime_;
		lastLogoutTime_ = other.lastLogoutTime_;
		lastDailyResetTime_ = other.lastDailyResetTime_;
		baseData_ = ((other.baseData_ != null) ? other.baseData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserBase Clone()
	{
		return new UserBase(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserBase);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserBase other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Account != other.Account)
		{
			return false;
		}
		if (Channel != other.Channel)
		{
			return false;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (UserName != other.UserName)
		{
			return false;
		}
		if (ServerId != other.ServerId)
		{
			return false;
		}
		if (ServerName != other.ServerName)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (CreateTime != other.CreateTime)
		{
			return false;
		}
		if (LastLoginTime != other.LastLoginTime)
		{
			return false;
		}
		if (LastLogoutTime != other.LastLogoutTime)
		{
			return false;
		}
		if (LastDailyResetTime != other.LastDailyResetTime)
		{
			return false;
		}
		if (!object.Equals(BaseData, other.BaseData))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Account.Length != 0)
		{
			num ^= Account.GetHashCode();
		}
		if (Channel.Length != 0)
		{
			num ^= Channel.GetHashCode();
		}
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (UserName.Length != 0)
		{
			num ^= UserName.GetHashCode();
		}
		if (ServerId != 0)
		{
			num ^= ServerId.GetHashCode();
		}
		if (ServerName.Length != 0)
		{
			num ^= ServerName.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (CreateTime != 0L)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (LastLoginTime != 0L)
		{
			num ^= LastLoginTime.GetHashCode();
		}
		if (LastLogoutTime != 0L)
		{
			num ^= LastLogoutTime.GetHashCode();
		}
		if (LastDailyResetTime != 0L)
		{
			num ^= LastDailyResetTime.GetHashCode();
		}
		if (baseData_ != null)
		{
			num ^= BaseData.GetHashCode();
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
		if (Account.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(Account);
		}
		if (Channel.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Channel);
		}
		if (UserId != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(UserId);
		}
		if (UserName.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(UserName);
		}
		if (ServerId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(ServerId);
		}
		if (ServerName.Length != 0)
		{
			output.WriteRawTag(50);
			output.WriteString(ServerName);
		}
		if (Level != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(Level);
		}
		if (CreateTime != 0L)
		{
			output.WriteRawTag(64);
			output.WriteInt64(CreateTime);
		}
		if (LastLoginTime != 0L)
		{
			output.WriteRawTag(72);
			output.WriteInt64(LastLoginTime);
		}
		if (LastLogoutTime != 0L)
		{
			output.WriteRawTag(80);
			output.WriteInt64(LastLogoutTime);
		}
		if (LastDailyResetTime != 0L)
		{
			output.WriteRawTag(88);
			output.WriteInt64(LastDailyResetTime);
		}
		if (baseData_ != null)
		{
			output.WriteRawTag(98);
			output.WriteMessage(BaseData);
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
		if (Account.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Account);
		}
		if (Channel.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Channel);
		}
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (UserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserName);
		}
		if (ServerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ServerId);
		}
		if (ServerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ServerName);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (CreateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreateTime);
		}
		if (LastLoginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastLoginTime);
		}
		if (LastLogoutTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastLogoutTime);
		}
		if (LastDailyResetTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastDailyResetTime);
		}
		if (baseData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BaseData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserBase other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Account.Length != 0)
		{
			Account = other.Account;
		}
		if (other.Channel.Length != 0)
		{
			Channel = other.Channel;
		}
		if (other.UserId != 0)
		{
			UserId = other.UserId;
		}
		if (other.UserName.Length != 0)
		{
			UserName = other.UserName;
		}
		if (other.ServerId != 0)
		{
			ServerId = other.ServerId;
		}
		if (other.ServerName.Length != 0)
		{
			ServerName = other.ServerName;
		}
		if (other.Level != 0)
		{
			Level = other.Level;
		}
		if (other.CreateTime != 0L)
		{
			CreateTime = other.CreateTime;
		}
		if (other.LastLoginTime != 0L)
		{
			LastLoginTime = other.LastLoginTime;
		}
		if (other.LastLogoutTime != 0L)
		{
			LastLogoutTime = other.LastLogoutTime;
		}
		if (other.LastDailyResetTime != 0L)
		{
			LastDailyResetTime = other.LastDailyResetTime;
		}
		if (other.baseData_ != null)
		{
			if (baseData_ == null)
			{
				BaseData = new UserBaseData();
			}
			BaseData.MergeFrom(other.BaseData);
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
			case 10u:
				Account = input.ReadString();
				break;
			case 18u:
				Channel = input.ReadString();
				break;
			case 24u:
				UserId = input.ReadUInt32();
				break;
			case 34u:
				UserName = input.ReadString();
				break;
			case 40u:
				ServerId = input.ReadInt32();
				break;
			case 50u:
				ServerName = input.ReadString();
				break;
			case 56u:
				Level = input.ReadInt32();
				break;
			case 64u:
				CreateTime = input.ReadInt64();
				break;
			case 72u:
				LastLoginTime = input.ReadInt64();
				break;
			case 80u:
				LastLogoutTime = input.ReadInt64();
				break;
			case 88u:
				LastDailyResetTime = input.ReadInt64();
				break;
			case 98u:
				if (baseData_ == null)
				{
					BaseData = new UserBaseData();
				}
				input.ReadMessage(BaseData);
				break;
			}
		}
	}
}
