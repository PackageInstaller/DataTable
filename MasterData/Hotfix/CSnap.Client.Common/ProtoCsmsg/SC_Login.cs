using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_Login : IMessage<SC_Login>, IMessage, IEquatable<SC_Login>, IDeepCloneable<SC_Login>
{
	private static readonly MessageParser<SC_Login> _parser = new MessageParser<SC_Login>(() => new SC_Login());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private uint id_;

	public const int NickNameFieldNumber = 2;

	private string nickName_ = "";

	public const int AccountIdFieldNumber = 3;

	private string accountId_ = "";

	public const int CreateTimeFieldNumber = 4;

	private long createTime_;

	public const int StatisticDataFieldNumber = 5;

	private UserStatisticData statisticData_;

	public const int ServerInfoFieldNumber = 6;

	private ServerInfo serverInfo_;

	public const int DefaultNameNeedModifyFieldNumber = 7;

	private bool defaultNameNeedModify_;

	public const int ErrorCodeFieldNumber = 9;

	private int errorCode_;

	public const int TodayFirstLoginFieldNumber = 10;

	private bool todayFirstLogin_;

	public const int PassDungeonGuideFieldNumber = 11;

	private bool passDungeonGuide_;

	public const int OpenedPushMsgsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_openedPushMsgs_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> openedPushMsgs_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_Login> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NickName
	{
		get
		{
			return nickName_;
		}
		set
		{
			nickName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AccountId
	{
		get
		{
			return accountId_;
		}
		set
		{
			accountId_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ServerInfo ServerInfo
	{
		get
		{
			return serverInfo_;
		}
		set
		{
			serverInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DefaultNameNeedModify
	{
		get
		{
			return defaultNameNeedModify_;
		}
		set
		{
			defaultNameNeedModify_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool TodayFirstLogin
	{
		get
		{
			return todayFirstLogin_;
		}
		set
		{
			todayFirstLogin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PassDungeonGuide
	{
		get
		{
			return passDungeonGuide_;
		}
		set
		{
			passDungeonGuide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OpenedPushMsgs => openedPushMsgs_;

	[DebuggerNonUserCode]
	public SC_Login()
	{
	}

	[DebuggerNonUserCode]
	public SC_Login(SC_Login other)
		: this()
	{
		id_ = other.id_;
		nickName_ = other.nickName_;
		accountId_ = other.accountId_;
		createTime_ = other.createTime_;
		statisticData_ = ((other.statisticData_ != null) ? other.statisticData_.Clone() : null);
		serverInfo_ = ((other.serverInfo_ != null) ? other.serverInfo_.Clone() : null);
		defaultNameNeedModify_ = other.defaultNameNeedModify_;
		errorCode_ = other.errorCode_;
		todayFirstLogin_ = other.todayFirstLogin_;
		passDungeonGuide_ = other.passDungeonGuide_;
		openedPushMsgs_ = other.openedPushMsgs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_Login Clone()
	{
		return new SC_Login(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_Login);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_Login other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (NickName != other.NickName)
		{
			return false;
		}
		if (AccountId != other.AccountId)
		{
			return false;
		}
		if (CreateTime != other.CreateTime)
		{
			return false;
		}
		if (!object.Equals(StatisticData, other.StatisticData))
		{
			return false;
		}
		if (!object.Equals(ServerInfo, other.ServerInfo))
		{
			return false;
		}
		if (DefaultNameNeedModify != other.DefaultNameNeedModify)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (TodayFirstLogin != other.TodayFirstLogin)
		{
			return false;
		}
		if (PassDungeonGuide != other.PassDungeonGuide)
		{
			return false;
		}
		if (!openedPushMsgs_.Equals(other.openedPushMsgs_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (NickName.Length != 0)
		{
			num ^= NickName.GetHashCode();
		}
		if (AccountId.Length != 0)
		{
			num ^= AccountId.GetHashCode();
		}
		if (CreateTime != 0L)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (statisticData_ != null)
		{
			num ^= StatisticData.GetHashCode();
		}
		if (serverInfo_ != null)
		{
			num ^= ServerInfo.GetHashCode();
		}
		if (DefaultNameNeedModify)
		{
			num ^= DefaultNameNeedModify.GetHashCode();
		}
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (TodayFirstLogin)
		{
			num ^= TodayFirstLogin.GetHashCode();
		}
		if (PassDungeonGuide)
		{
			num ^= PassDungeonGuide.GetHashCode();
		}
		num ^= openedPushMsgs_.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Id);
		}
		if (NickName.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(NickName);
		}
		if (AccountId.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(AccountId);
		}
		if (CreateTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(CreateTime);
		}
		if (statisticData_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(StatisticData);
		}
		if (serverInfo_ != null)
		{
			output.WriteRawTag(50);
			output.WriteMessage(ServerInfo);
		}
		if (DefaultNameNeedModify)
		{
			output.WriteRawTag(56);
			output.WriteBool(DefaultNameNeedModify);
		}
		if (ErrorCode != 0)
		{
			output.WriteRawTag(72);
			output.WriteInt32(ErrorCode);
		}
		if (TodayFirstLogin)
		{
			output.WriteRawTag(80);
			output.WriteBool(TodayFirstLogin);
		}
		if (PassDungeonGuide)
		{
			output.WriteRawTag(88);
			output.WriteBool(PassDungeonGuide);
		}
		openedPushMsgs_.WriteTo(output, _repeated_openedPushMsgs_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Id);
		}
		if (NickName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NickName);
		}
		if (AccountId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AccountId);
		}
		if (CreateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreateTime);
		}
		if (statisticData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatisticData);
		}
		if (serverInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ServerInfo);
		}
		if (DefaultNameNeedModify)
		{
			num += 2;
		}
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (TodayFirstLogin)
		{
			num += 2;
		}
		if (PassDungeonGuide)
		{
			num += 2;
		}
		num += openedPushMsgs_.CalculateSize(_repeated_openedPushMsgs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_Login other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.NickName.Length != 0)
		{
			NickName = other.NickName;
		}
		if (other.AccountId.Length != 0)
		{
			AccountId = other.AccountId;
		}
		if (other.CreateTime != 0L)
		{
			CreateTime = other.CreateTime;
		}
		if (other.statisticData_ != null)
		{
			if (statisticData_ == null)
			{
				StatisticData = new UserStatisticData();
			}
			StatisticData.MergeFrom(other.StatisticData);
		}
		if (other.serverInfo_ != null)
		{
			if (serverInfo_ == null)
			{
				ServerInfo = new ServerInfo();
			}
			ServerInfo.MergeFrom(other.ServerInfo);
		}
		if (other.DefaultNameNeedModify)
		{
			DefaultNameNeedModify = other.DefaultNameNeedModify;
		}
		if (other.ErrorCode != 0)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.TodayFirstLogin)
		{
			TodayFirstLogin = other.TodayFirstLogin;
		}
		if (other.PassDungeonGuide)
		{
			PassDungeonGuide = other.PassDungeonGuide;
		}
		openedPushMsgs_.Add(other.openedPushMsgs_);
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
			case 8u:
				Id = input.ReadUInt32();
				break;
			case 18u:
				NickName = input.ReadString();
				break;
			case 26u:
				AccountId = input.ReadString();
				break;
			case 32u:
				CreateTime = input.ReadInt64();
				break;
			case 42u:
				if (statisticData_ == null)
				{
					StatisticData = new UserStatisticData();
				}
				input.ReadMessage(StatisticData);
				break;
			case 50u:
				if (serverInfo_ == null)
				{
					ServerInfo = new ServerInfo();
				}
				input.ReadMessage(ServerInfo);
				break;
			case 56u:
				DefaultNameNeedModify = input.ReadBool();
				break;
			case 72u:
				ErrorCode = input.ReadInt32();
				break;
			case 80u:
				TodayFirstLogin = input.ReadBool();
				break;
			case 88u:
				PassDungeonGuide = input.ReadBool();
				break;
			case 96u:
			case 98u:
				openedPushMsgs_.AddEntriesFrom(input, _repeated_openedPushMsgs_codec);
				break;
			}
		}
	}
}
