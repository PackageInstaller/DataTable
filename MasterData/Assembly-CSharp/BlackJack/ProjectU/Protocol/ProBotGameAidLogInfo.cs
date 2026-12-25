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
	public ProBotGameAidLogInfo(ProBotGameAidLogInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		ProviderUserId_ = p1.ProviderUserId_;
		AidUserId_ = p1.AidUserId_;
		AidUserLevel_ = p1.AidUserLevel_;
		AidUserName_ = p1.AidUserName_;
		AidCharId_ = p1.AidCharId_.Clone();
		BattleSceneId_ = p1.BattleSceneId_;
		BattleType_ = p1.BattleType_;
		LogTime_ = p1.LogTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameAidLogInfo Clone()
	{
		return new ProBotGameAidLogInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameAidLogInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameAidLogInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (ProviderUserId != p1.ProviderUserId)
		{
			return false;
		}
		if (AidUserId != p1.AidUserId)
		{
			return false;
		}
		if (AidUserLevel != p1.AidUserLevel)
		{
			return false;
		}
		if (AidUserName != p1.AidUserName)
		{
			return false;
		}
		if (!AidCharId_.Equals(p1.AidCharId_))
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (LogTime != p1.LogTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(Id);
		}
		if (ProviderUserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(ProviderUserId);
		}
		if (AidUserId.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(AidUserId);
		}
		if (AidUserLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(AidUserLevel);
		}
		if (AidUserName.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(AidUserName);
		}
		AidCharId_.WriteTo(p1, _repeated_AidCharId_codec);
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BattleSceneId);
		}
		if (BattleType != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BattleType);
		}
		if (LogTime != 0L)
		{
			p1.WriteRawTag(72);
			p1.WriteInt64(LogTime);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProBotGameAidLogInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0L)
			{
				Id = p1.Id;
			}
			if (p1.ProviderUserId.Length != 0)
			{
				ProviderUserId = p1.ProviderUserId;
			}
			if (p1.AidUserId.Length != 0)
			{
				AidUserId = p1.AidUserId;
			}
			if (p1.AidUserLevel != 0)
			{
				AidUserLevel = p1.AidUserLevel;
			}
			if (p1.AidUserName.Length != 0)
			{
				AidUserName = p1.AidUserName;
			}
			AidCharId_.Add(p1.AidCharId_);
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			if (p1.BattleType != 0)
			{
				BattleType = p1.BattleType;
			}
			if (p1.LogTime != 0L)
			{
				LogTime = p1.LogTime;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Id = p1.ReadUInt64();
				break;
			case 18u:
				ProviderUserId = p1.ReadString();
				break;
			case 26u:
				AidUserId = p1.ReadString();
				break;
			case 32u:
				AidUserLevel = p1.ReadInt32();
				break;
			case 42u:
				AidUserName = p1.ReadString();
				break;
			case 48u:
			case 50u:
				AidCharId_.AddEntriesFrom(p1, _repeated_AidCharId_codec);
				break;
			case 56u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 64u:
				BattleType = p1.ReadInt32();
				break;
			case 72u:
				LogTime = p1.ReadInt64();
				break;
			}
		}
	}
}
