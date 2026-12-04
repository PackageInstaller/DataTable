using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserBase : IMessage<UserBase>, IMessage, IEquatable<UserBase>, IDeepCloneable<UserBase>
{
	private static readonly MessageParser<UserBase> _parser = new MessageParser<UserBase>(() => new UserBase());

	private UnknownFieldSet _unknownFields;

	public const int HeadFieldNumber = 1;

	private UserHead head_;

	public const int ServerIdFieldNumber = 2;

	private int serverId_;

	public const int UserIdFieldNumber = 3;

	private uint userId_;

	public const int UserNameFieldNumber = 4;

	private string userName_ = "";

	public const int SignatureFieldNumber = 5;

	private string signature_ = "";

	public const int ServerNameFieldNumber = 6;

	private string serverName_ = "";

	public const int StatisticDataFieldNumber = 7;

	private UserStatisticData statisticData_;

	public const int AccountFieldNumber = 8;

	private string account_ = "";

	public const int LevelFieldNumber = 9;

	private int level_;

	public const int LastLoginTsFieldNumber = 10;

	private long lastLoginTs_;

	public const int IsOnlineFieldNumber = 11;

	private bool isOnline_;

	public const int GuestFieldNumber = 12;

	private bool guest_;

	public const int SkinShowDataFieldNumber = 14;

	private static readonly FieldCodec<UserSkinShowData> _repeated_skinShowData_codec = FieldCodec.ForMessage(114u, UserSkinShowData.Parser);

	private readonly RepeatedField<UserSkinShowData> skinShowData_ = new RepeatedField<UserSkinShowData>();

	[DebuggerNonUserCode]
	public static MessageParser<UserBase> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserHead Head
	{
		get
		{
			return head_;
		}
		set
		{
			head_ = value;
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
	public string Signature
	{
		get
		{
			return signature_;
		}
		set
		{
			signature_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public UserStatisticData StatisticData
	{
		get
		{
			return statisticData_;
		}
		set
		{
			statisticData_ = value;
		}
	}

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
	public long LastLoginTs
	{
		get
		{
			return lastLoginTs_;
		}
		set
		{
			lastLoginTs_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsOnline
	{
		get
		{
			return isOnline_;
		}
		set
		{
			isOnline_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Guest
	{
		get
		{
			return guest_;
		}
		set
		{
			guest_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<UserSkinShowData> SkinShowData => skinShowData_;

	[DebuggerNonUserCode]
	public UserBase()
	{
	}

	[DebuggerNonUserCode]
	public UserBase(UserBase other)
		: this()
	{
		head_ = ((other.head_ != null) ? other.head_.Clone() : null);
		serverId_ = other.serverId_;
		userId_ = other.userId_;
		userName_ = other.userName_;
		signature_ = other.signature_;
		serverName_ = other.serverName_;
		statisticData_ = ((other.statisticData_ != null) ? other.statisticData_.Clone() : null);
		account_ = other.account_;
		level_ = other.level_;
		lastLoginTs_ = other.lastLoginTs_;
		isOnline_ = other.isOnline_;
		guest_ = other.guest_;
		skinShowData_ = other.skinShowData_.Clone();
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
		if (!object.Equals(Head, other.Head))
		{
			return false;
		}
		if (ServerId != other.ServerId)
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
		if (Signature != other.Signature)
		{
			return false;
		}
		if (ServerName != other.ServerName)
		{
			return false;
		}
		if (!object.Equals(StatisticData, other.StatisticData))
		{
			return false;
		}
		if (Account != other.Account)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (LastLoginTs != other.LastLoginTs)
		{
			return false;
		}
		if (IsOnline != other.IsOnline)
		{
			return false;
		}
		if (Guest != other.Guest)
		{
			return false;
		}
		if (!skinShowData_.Equals(other.skinShowData_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (head_ != null)
		{
			num ^= Head.GetHashCode();
		}
		if (ServerId != 0)
		{
			num ^= ServerId.GetHashCode();
		}
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (UserName.Length != 0)
		{
			num ^= UserName.GetHashCode();
		}
		if (Signature.Length != 0)
		{
			num ^= Signature.GetHashCode();
		}
		if (ServerName.Length != 0)
		{
			num ^= ServerName.GetHashCode();
		}
		if (statisticData_ != null)
		{
			num ^= StatisticData.GetHashCode();
		}
		if (Account.Length != 0)
		{
			num ^= Account.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (LastLoginTs != 0L)
		{
			num ^= LastLoginTs.GetHashCode();
		}
		if (IsOnline)
		{
			num ^= IsOnline.GetHashCode();
		}
		if (Guest)
		{
			num ^= Guest.GetHashCode();
		}
		num ^= skinShowData_.GetHashCode();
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
		if (head_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Head);
		}
		if (ServerId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ServerId);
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
		if (Signature.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteString(Signature);
		}
		if (ServerName.Length != 0)
		{
			output.WriteRawTag(50);
			output.WriteString(ServerName);
		}
		if (statisticData_ != null)
		{
			output.WriteRawTag(58);
			output.WriteMessage(StatisticData);
		}
		if (Account.Length != 0)
		{
			output.WriteRawTag(66);
			output.WriteString(Account);
		}
		if (Level != 0)
		{
			output.WriteRawTag(72);
			output.WriteInt32(Level);
		}
		if (LastLoginTs != 0L)
		{
			output.WriteRawTag(80);
			output.WriteInt64(LastLoginTs);
		}
		if (IsOnline)
		{
			output.WriteRawTag(88);
			output.WriteBool(IsOnline);
		}
		if (Guest)
		{
			output.WriteRawTag(96);
			output.WriteBool(Guest);
		}
		skinShowData_.WriteTo(output, _repeated_skinShowData_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (head_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Head);
		}
		if (ServerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ServerId);
		}
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (UserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserName);
		}
		if (Signature.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Signature);
		}
		if (ServerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ServerName);
		}
		if (statisticData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatisticData);
		}
		if (Account.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Account);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (LastLoginTs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastLoginTs);
		}
		if (IsOnline)
		{
			num += 2;
		}
		if (Guest)
		{
			num += 2;
		}
		num += skinShowData_.CalculateSize(_repeated_skinShowData_codec);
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
		if (other.head_ != null)
		{
			if (head_ == null)
			{
				Head = new UserHead();
			}
			Head.MergeFrom(other.Head);
		}
		if (other.ServerId != 0)
		{
			ServerId = other.ServerId;
		}
		if (other.UserId != 0)
		{
			UserId = other.UserId;
		}
		if (other.UserName.Length != 0)
		{
			UserName = other.UserName;
		}
		if (other.Signature.Length != 0)
		{
			Signature = other.Signature;
		}
		if (other.ServerName.Length != 0)
		{
			ServerName = other.ServerName;
		}
		if (other.statisticData_ != null)
		{
			if (statisticData_ == null)
			{
				StatisticData = new UserStatisticData();
			}
			StatisticData.MergeFrom(other.StatisticData);
		}
		if (other.Account.Length != 0)
		{
			Account = other.Account;
		}
		if (other.Level != 0)
		{
			Level = other.Level;
		}
		if (other.LastLoginTs != 0L)
		{
			LastLoginTs = other.LastLoginTs;
		}
		if (other.IsOnline)
		{
			IsOnline = other.IsOnline;
		}
		if (other.Guest)
		{
			Guest = other.Guest;
		}
		skinShowData_.Add(other.skinShowData_);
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
				if (head_ == null)
				{
					Head = new UserHead();
				}
				input.ReadMessage(Head);
				break;
			case 16u:
				ServerId = input.ReadInt32();
				break;
			case 24u:
				UserId = input.ReadUInt32();
				break;
			case 34u:
				UserName = input.ReadString();
				break;
			case 42u:
				Signature = input.ReadString();
				break;
			case 50u:
				ServerName = input.ReadString();
				break;
			case 58u:
				if (statisticData_ == null)
				{
					StatisticData = new UserStatisticData();
				}
				input.ReadMessage(StatisticData);
				break;
			case 66u:
				Account = input.ReadString();
				break;
			case 72u:
				Level = input.ReadInt32();
				break;
			case 80u:
				LastLoginTs = input.ReadInt64();
				break;
			case 88u:
				IsOnline = input.ReadBool();
				break;
			case 96u:
				Guest = input.ReadBool();
				break;
			case 114u:
				skinShowData_.AddEntriesFrom(input, _repeated_skinShowData_codec);
				break;
			}
		}
	}
}
