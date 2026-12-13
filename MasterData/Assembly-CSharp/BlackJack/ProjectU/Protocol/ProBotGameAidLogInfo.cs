using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameAidLogInfo : IMessage<ProBotGameAidLogInfo>, IMessage, IEquatable<ProBotGameAidLogInfo>, IDeepCloneable<ProBotGameAidLogInfo>
{
	private static readonly MessageParser<ProBotGameAidLogInfo> _parser = new MessageParser<ProBotGameAidLogInfo>(() => new ProBotGameAidLogInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private ulong Id_;

	public const int ProviderUserIdFieldNumber = 2;

	private string ProviderUserId_ = "";

	public const int AidUserIdFieldNumber = 3;

	private string AidUserId_ = "";

	public const int AidUserLevelFieldNumber = 4;

	private int AidUserLevel_;

	public const int AidUserNameFieldNumber = 5;

	private string AidUserName_ = "";

	public const int AidCharIdFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AidCharId_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> AidCharId_ = new RepeatedField<int>();

	public const int BattleSceneIdFieldNumber = 7;

	private int BattleSceneId_;

	public const int BattleTypeFieldNumber = 8;

	private int BattleType_;

	public const int LogTimeFieldNumber = 9;

	private long LogTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameAidLogInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ProviderUserId
	{
		get
		{
			return ProviderUserId_;
		}
		set
		{
			ProviderUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AidUserId
	{
		get
		{
			return AidUserId_;
		}
		set
		{
			AidUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int AidUserLevel
	{
		get
		{
			return AidUserLevel_;
		}
		set
		{
			AidUserLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string AidUserName
	{
		get
		{
			return AidUserName_;
		}
		set
		{
			AidUserName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AidCharId => AidCharId_;

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LogTime
	{
		get
		{
			return LogTime_;
		}
		set
		{
			LogTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameAidLogInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameAidLogInfo(ProBotGameAidLogInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		ProviderUserId_ = _1.ProviderUserId_;
		AidUserId_ = _1.AidUserId_;
		AidUserLevel_ = _1.AidUserLevel_;
		AidUserName_ = _1.AidUserName_;
		AidCharId_ = _1.AidCharId_.Clone();
		BattleSceneId_ = _1.BattleSceneId_;
		BattleType_ = _1.BattleType_;
		LogTime_ = _1.LogTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameAidLogInfo Clone()
	{
		return new ProBotGameAidLogInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameAidLogInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameAidLogInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (ProviderUserId != _1.ProviderUserId)
		{
			return false;
		}
		if (AidUserId != _1.AidUserId)
		{
			return false;
		}
		if (AidUserLevel != _1.AidUserLevel)
		{
			return false;
		}
		if (AidUserName != _1.AidUserName)
		{
			return false;
		}
		if (!AidCharId_.Equals(_1.AidCharId_))
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		if (LogTime != _1.LogTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (ProviderUserId.Length != 0)
		{
			num ^= ProviderUserId.GetHashCode();
		}
		if (AidUserId.Length != 0)
		{
			num ^= AidUserId.GetHashCode();
		}
		if (AidUserLevel != 0)
		{
			num ^= AidUserLevel.GetHashCode();
		}
		if (AidUserName.Length != 0)
		{
			num ^= AidUserName.GetHashCode();
		}
		num ^= AidCharId_.GetHashCode();
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (LogTime != 0L)
		{
			num ^= LogTime.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(Id);
		}
		if (ProviderUserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(ProviderUserId);
		}
		if (AidUserId.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(AidUserId);
		}
		if (AidUserLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AidUserLevel);
		}
		if (AidUserName.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(AidUserName);
		}
		AidCharId_.WriteTo(_1, _repeated_AidCharId_codec);
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BattleSceneId);
		}
		if (BattleType != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BattleType);
		}
		if (LogTime != 0L)
		{
			_1.WriteRawTag(72);
			_1.WriteInt64(LogTime);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Id);
		}
		if (ProviderUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ProviderUserId);
		}
		if (AidUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AidUserId);
		}
		if (AidUserLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AidUserLevel);
		}
		if (AidUserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AidUserName);
		}
		num += AidCharId_.CalculateSize(_repeated_AidCharId_codec);
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (LogTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LogTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameAidLogInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0L)
			{
				Id = _1.Id;
			}
			if (_1.ProviderUserId.Length != 0)
			{
				ProviderUserId = _1.ProviderUserId;
			}
			if (_1.AidUserId.Length != 0)
			{
				AidUserId = _1.AidUserId;
			}
			if (_1.AidUserLevel != 0)
			{
				AidUserLevel = _1.AidUserLevel;
			}
			if (_1.AidUserName.Length != 0)
			{
				AidUserName = _1.AidUserName;
			}
			AidCharId_.Add(_1.AidCharId_);
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
			}
			if (_1.BattleType != 0)
			{
				BattleType = _1.BattleType;
			}
			if (_1.LogTime != 0L)
			{
				LogTime = _1.LogTime;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Id = _1.ReadUInt64();
				break;
			case 18u:
				ProviderUserId = _1.ReadString();
				break;
			case 26u:
				AidUserId = _1.ReadString();
				break;
			case 32u:
				AidUserLevel = _1.ReadInt32();
				break;
			case 42u:
				AidUserName = _1.ReadString();
				break;
			case 48u:
			case 50u:
				AidCharId_.AddEntriesFrom(_1, _repeated_AidCharId_codec);
				break;
			case 56u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 64u:
				BattleType = _1.ReadInt32();
				break;
			case 72u:
				LogTime = _1.ReadInt64();
				break;
			}
		}
	}
}
