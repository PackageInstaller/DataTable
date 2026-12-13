using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueChallengeEventInfo : IMessage<ConfigDataCliqueChallengeEventInfo>, IMessage, IEquatable<ConfigDataCliqueChallengeEventInfo>, IDeepCloneable<ConfigDataCliqueChallengeEventInfo>
{
	private static readonly MessageParser<ConfigDataCliqueChallengeEventInfo> _parser = new MessageParser<ConfigDataCliqueChallengeEventInfo>(() => new ConfigDataCliqueChallengeEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CliqueTypeFieldNumber = 3;

	private CliqueChallengeCliqueType CliqueType_;

	public const int CliqueEventTypeFieldNumber = 4;

	private CliqueChallengeEventType CliqueEventType_;

	public const int CompleteCondListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_CompleteCondList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> CompleteCondList_ = CommonFields.DefaultInts;

	public const int FormationCountFieldNumber = 6;

	private int FormationCount_;

	public const int BattleAssistIdFieldNumber = 7;

	private int BattleAssistId_;

	public const int StarGroupIdFieldNumber = 8;

	private int StarGroupId_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 10;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueChallengeEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueChallengeEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCliqueType CliqueType
	{
		get
		{
			return CliqueType_;
		}
		set
		{
			CliqueType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CliqueChallengeEventType CliqueEventType
	{
		get
		{
			return CliqueEventType_;
		}
		set
		{
			CliqueEventType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompleteCondList => CompleteCondList_;

	[DebuggerNonUserCode]
	public int FormationCount
	{
		get
		{
			return FormationCount_;
		}
		set
		{
			FormationCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarGroupId
	{
		get
		{
			return StarGroupId_;
		}
		set
		{
			StarGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeEventInfo(ConfigDataCliqueChallengeEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CliqueType_ = _1.CliqueType_;
		CliqueEventType_ = _1.CliqueEventType_;
		CompleteCondList_ = _1.CompleteCondList_.Clone();
		FormationCount_ = _1.FormationCount_;
		BattleAssistId_ = _1.BattleAssistId_;
		StarGroupId_ = _1.StarGroupId_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeEventInfo Clone()
	{
		return new ConfigDataCliqueChallengeEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCliqueChallengeEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeEventInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (CliqueType != _1.CliqueType)
		{
			return false;
		}
		if (CliqueEventType != _1.CliqueEventType)
		{
			return false;
		}
		if (!CompleteCondList_.Equals(_1.CompleteCondList_))
		{
			return false;
		}
		if (FormationCount != _1.FormationCount)
		{
			return false;
		}
		if (BattleAssistId != _1.BattleAssistId)
		{
			return false;
		}
		if (StarGroupId != _1.StarGroupId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (CliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			num ^= CliqueType.GetHashCode();
		}
		if (CliqueEventType != CliqueChallengeEventType.CliqueChallengeEventType_Unknow)
		{
			num ^= CliqueEventType.GetHashCode();
		}
		num ^= CompleteCondList_.GetHashCode();
		if (FormationCount != 0)
		{
			num ^= FormationCount.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		if (StarGroupId != 0)
		{
			num ^= StarGroupId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)CliqueType);
		}
		if (CliqueEventType != CliqueChallengeEventType.CliqueChallengeEventType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)CliqueEventType);
		}
		CompleteCondList_.WriteTo(_1, _repeated_CompleteCondList_codec);
		if (FormationCount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(FormationCount);
		}
		if (BattleAssistId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BattleAssistId);
		}
		if (StarGroupId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(StarGroupId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(DescStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (CliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CliqueType);
		}
		if (CliqueEventType != CliqueChallengeEventType.CliqueChallengeEventType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CliqueEventType);
		}
		num += CompleteCondList_.CalculateSize(_repeated_CompleteCondList_codec);
		if (FormationCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FormationCount);
		}
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		if (StarGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarGroupId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCliqueChallengeEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			CliqueType = _1.CliqueType;
		}
		if (_1.CliqueEventType != CliqueChallengeEventType.CliqueChallengeEventType_Unknow)
		{
			CliqueEventType = _1.CliqueEventType;
		}
		if (CompleteCondList_ == CommonFields.DefaultInts)
		{
			CompleteCondList_ = CommonFields.TempInts;
			CompleteCondList_.Add(_1.CompleteCondList_);
			if (CompleteCondList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CompleteCondList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CompleteCondList_.Add(_1.CompleteCondList_);
		}
		if (_1.FormationCount != 0)
		{
			FormationCount = _1.FormationCount;
		}
		if (_1.BattleAssistId != 0)
		{
			BattleAssistId = _1.BattleAssistId;
		}
		if (_1.StarGroupId != 0)
		{
			StarGroupId = _1.StarGroupId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				CliqueType_ = (CliqueChallengeCliqueType)_1.ReadEnum();
				break;
			case 32u:
				CliqueEventType_ = (CliqueChallengeEventType)_1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (CompleteCondList_ == CommonFields.DefaultInts)
				{
					CompleteCondList_ = CommonFields.TempInts;
					CompleteCondList_.AddEntriesFrom(_1, _repeated_CompleteCondList_codec);
					if (CompleteCondList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CompleteCondList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CompleteCondList_.AddEntriesFrom(_1, _repeated_CompleteCondList_codec);
				}
				break;
			case 48u:
				FormationCount = _1.ReadInt32();
				break;
			case 56u:
				BattleAssistId = _1.ReadInt32();
				break;
			case 64u:
				StarGroupId = _1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
