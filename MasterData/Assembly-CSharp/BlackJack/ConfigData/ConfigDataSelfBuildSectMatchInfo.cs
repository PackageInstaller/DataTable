using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectMatchInfo : IMessage<ConfigDataSelfBuildSectMatchInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectMatchInfo>, IDeepCloneable<ConfigDataSelfBuildSectMatchInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectMatchInfo> _parser = new MessageParser<ConfigDataSelfBuildSectMatchInfo>(() => new ConfigDataSelfBuildSectMatchInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ForceRangeFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ForceRange_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ForceRange_ = CommonFields.DefaultInts;

	public const int TargetNumFieldNumber = 4;

	private int TargetNum_;

	public const int MatchForceRangeFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_MatchForceRange_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> MatchForceRange_ = CommonFields.DefaultInts;

	public const int MatchLevelRangeFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_MatchLevelRange_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> MatchLevelRange_ = CommonFields.DefaultInts;

	public const int MatchExtendsFieldNumber = 7;

	private static readonly FieldCodec<MatchExtendRule> _repeated_MatchExtends_codec = FieldCodec.ForMessage(58u, MatchExtendRule.Parser);

	private RepeatedField<MatchExtendRule> MatchExtends_ = CommonFields.DefaultMatchExtendRules;

	public const int FirstMatchRobotTimesFieldNumber = 8;

	private int FirstMatchRobotTimes_;

	public const int BattleFailTimesFieldNumber = 9;

	private int BattleFailTimes_;

	public const int UseRobotFillFieldNumber = 10;

	private int UseRobotFill_;

	public const int DescStrKeyFieldNumber = 11;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectMatchInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectMatchInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ForceRange => ForceRange_;

	[DebuggerNonUserCode]
	public int TargetNum
	{
		get
		{
			return TargetNum_;
		}
		set
		{
			TargetNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MatchForceRange => MatchForceRange_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MatchLevelRange => MatchLevelRange_;

	[DebuggerNonUserCode]
	public RepeatedField<MatchExtendRule> MatchExtends => MatchExtends_;

	[DebuggerNonUserCode]
	public int FirstMatchRobotTimes
	{
		get
		{
			return FirstMatchRobotTimes_;
		}
		set
		{
			FirstMatchRobotTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleFailTimes
	{
		get
		{
			return BattleFailTimes_;
		}
		set
		{
			BattleFailTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UseRobotFill
	{
		get
		{
			return UseRobotFill_;
		}
		set
		{
			UseRobotFill_ = value;
		}
	}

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
	public ConfigDataSelfBuildSectMatchInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectMatchInfo(ConfigDataSelfBuildSectMatchInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ForceRange_ = _1.ForceRange_.Clone();
		TargetNum_ = _1.TargetNum_;
		MatchForceRange_ = _1.MatchForceRange_.Clone();
		MatchLevelRange_ = _1.MatchLevelRange_.Clone();
		MatchExtends_ = _1.MatchExtends_.Clone();
		FirstMatchRobotTimes_ = _1.FirstMatchRobotTimes_;
		BattleFailTimes_ = _1.BattleFailTimes_;
		UseRobotFill_ = _1.UseRobotFill_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectMatchInfo Clone()
	{
		return new ConfigDataSelfBuildSectMatchInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectMatchInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectMatchInfo _1)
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
		if (!ForceRange_.Equals(_1.ForceRange_))
		{
			return false;
		}
		if (TargetNum != _1.TargetNum)
		{
			return false;
		}
		if (!MatchForceRange_.Equals(_1.MatchForceRange_))
		{
			return false;
		}
		if (!MatchLevelRange_.Equals(_1.MatchLevelRange_))
		{
			return false;
		}
		if (!MatchExtends_.Equals(_1.MatchExtends_))
		{
			return false;
		}
		if (FirstMatchRobotTimes != _1.FirstMatchRobotTimes)
		{
			return false;
		}
		if (BattleFailTimes != _1.BattleFailTimes)
		{
			return false;
		}
		if (UseRobotFill != _1.UseRobotFill)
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
		num ^= ForceRange_.GetHashCode();
		if (TargetNum != 0)
		{
			num ^= TargetNum.GetHashCode();
		}
		num ^= MatchForceRange_.GetHashCode();
		num ^= MatchLevelRange_.GetHashCode();
		num ^= MatchExtends_.GetHashCode();
		if (FirstMatchRobotTimes != 0)
		{
			num ^= FirstMatchRobotTimes.GetHashCode();
		}
		if (BattleFailTimes != 0)
		{
			num ^= BattleFailTimes.GetHashCode();
		}
		if (UseRobotFill != 0)
		{
			num ^= UseRobotFill.GetHashCode();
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
		ForceRange_.WriteTo(_1, _repeated_ForceRange_codec);
		if (TargetNum != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TargetNum);
		}
		MatchForceRange_.WriteTo(_1, _repeated_MatchForceRange_codec);
		MatchLevelRange_.WriteTo(_1, _repeated_MatchLevelRange_codec);
		MatchExtends_.WriteTo(_1, _repeated_MatchExtends_codec);
		if (FirstMatchRobotTimes != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(FirstMatchRobotTimes);
		}
		if (BattleFailTimes != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(BattleFailTimes);
		}
		if (UseRobotFill != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(UseRobotFill);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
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
		num += ForceRange_.CalculateSize(_repeated_ForceRange_codec);
		if (TargetNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetNum);
		}
		num += MatchForceRange_.CalculateSize(_repeated_MatchForceRange_codec);
		num += MatchLevelRange_.CalculateSize(_repeated_MatchLevelRange_codec);
		num += MatchExtends_.CalculateSize(_repeated_MatchExtends_codec);
		if (FirstMatchRobotTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstMatchRobotTimes);
		}
		if (BattleFailTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleFailTimes);
		}
		if (UseRobotFill != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseRobotFill);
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
	public void MergeFrom(ConfigDataSelfBuildSectMatchInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ForceRange_ == CommonFields.DefaultInts)
		{
			ForceRange_ = CommonFields.TempInts;
			ForceRange_.Add(_1.ForceRange_);
			if (ForceRange_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ForceRange_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ForceRange_.Add(_1.ForceRange_);
		}
		if (_1.TargetNum != 0)
		{
			TargetNum = _1.TargetNum;
		}
		if (MatchForceRange_ == CommonFields.DefaultInts)
		{
			MatchForceRange_ = CommonFields.TempInts;
			MatchForceRange_.Add(_1.MatchForceRange_);
			if (MatchForceRange_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MatchForceRange_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MatchForceRange_.Add(_1.MatchForceRange_);
		}
		if (MatchLevelRange_ == CommonFields.DefaultInts)
		{
			MatchLevelRange_ = CommonFields.TempInts;
			MatchLevelRange_.Add(_1.MatchLevelRange_);
			if (MatchLevelRange_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MatchLevelRange_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MatchLevelRange_.Add(_1.MatchLevelRange_);
		}
		if (MatchExtends_ == CommonFields.DefaultMatchExtendRules)
		{
			MatchExtends_ = CommonFields.TempMatchExtendRules;
			MatchExtends_.Add(_1.MatchExtends_);
			if (MatchExtends_.Count != 0)
			{
				CommonFields.TempMatchExtendRules = new RepeatedField<MatchExtendRule>();
			}
			else
			{
				MatchExtends_ = CommonFields.DefaultMatchExtendRules;
			}
		}
		else
		{
			MatchExtends_.Add(_1.MatchExtends_);
		}
		if (_1.FirstMatchRobotTimes != 0)
		{
			FirstMatchRobotTimes = _1.FirstMatchRobotTimes;
		}
		if (_1.BattleFailTimes != 0)
		{
			BattleFailTimes = _1.BattleFailTimes;
		}
		if (_1.UseRobotFill != 0)
		{
			UseRobotFill = _1.UseRobotFill;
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
			case 26u:
				if (ForceRange_ == CommonFields.DefaultInts)
				{
					ForceRange_ = CommonFields.TempInts;
					ForceRange_.AddEntriesFrom(_1, _repeated_ForceRange_codec);
					if (ForceRange_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ForceRange_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ForceRange_.AddEntriesFrom(_1, _repeated_ForceRange_codec);
				}
				break;
			case 32u:
				TargetNum = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (MatchForceRange_ == CommonFields.DefaultInts)
				{
					MatchForceRange_ = CommonFields.TempInts;
					MatchForceRange_.AddEntriesFrom(_1, _repeated_MatchForceRange_codec);
					if (MatchForceRange_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MatchForceRange_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MatchForceRange_.AddEntriesFrom(_1, _repeated_MatchForceRange_codec);
				}
				break;
			case 48u:
			case 50u:
				if (MatchLevelRange_ == CommonFields.DefaultInts)
				{
					MatchLevelRange_ = CommonFields.TempInts;
					MatchLevelRange_.AddEntriesFrom(_1, _repeated_MatchLevelRange_codec);
					if (MatchLevelRange_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MatchLevelRange_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MatchLevelRange_.AddEntriesFrom(_1, _repeated_MatchLevelRange_codec);
				}
				break;
			case 58u:
				if (MatchExtends_ == CommonFields.DefaultMatchExtendRules)
				{
					MatchExtends_ = CommonFields.TempMatchExtendRules;
					MatchExtends_.AddEntriesFrom(_1, _repeated_MatchExtends_codec);
					if (MatchExtends_.Count != 0)
					{
						CommonFields.TempMatchExtendRules = new RepeatedField<MatchExtendRule>();
					}
					else
					{
						MatchExtends_ = CommonFields.DefaultMatchExtendRules;
					}
				}
				else
				{
					MatchExtends_.AddEntriesFrom(_1, _repeated_MatchExtends_codec);
				}
				break;
			case 64u:
				FirstMatchRobotTimes = _1.ReadInt32();
				break;
			case 72u:
				BattleFailTimes = _1.ReadInt32();
				break;
			case 80u:
				UseRobotFill = _1.ReadInt32();
				break;
			case 90u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
