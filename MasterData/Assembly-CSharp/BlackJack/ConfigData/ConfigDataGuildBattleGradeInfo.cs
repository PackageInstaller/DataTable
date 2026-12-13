using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildBattleGradeInfo : IMessage<ConfigDataGuildBattleGradeInfo>, IMessage, IEquatable<ConfigDataGuildBattleGradeInfo>, IDeepCloneable<ConfigDataGuildBattleGradeInfo>
{
	private static readonly MessageParser<ConfigDataGuildBattleGradeInfo> _parser = new MessageParser<ConfigDataGuildBattleGradeInfo>(() => new ConfigDataGuildBattleGradeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GradeFieldNumber = 3;

	private GuildBattleGrade Grade_;

	public const int StarLimitFieldNumber = 4;

	private int StarLimit_;

	public const int GradeProtectTimesFieldNumber = 5;

	private int GradeProtectTimes_;

	public const int NotApplyStarFieldNumber = 6;

	private int NotApplyStar_;

	public const int BalanceListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_BalanceList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> BalanceList_ = CommonFields.DefaultInts;

	public const int ResPathFieldNumber = 8;

	private string ResPath_ = "";

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildBattleGradeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildBattleGradeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GuildBattleGrade Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarLimit
	{
		get
		{
			return StarLimit_;
		}
		set
		{
			StarLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GradeProtectTimes
	{
		get
		{
			return GradeProtectTimes_;
		}
		set
		{
			GradeProtectTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NotApplyStar
	{
		get
		{
			return NotApplyStar_;
		}
		set
		{
			NotApplyStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BalanceList => BalanceList_;

	[DebuggerNonUserCode]
	public string ResPath
	{
		get
		{
			return ResPath_;
		}
		set
		{
			ResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataGuildBattleGradeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleGradeInfo(ConfigDataGuildBattleGradeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Grade_ = _1.Grade_;
		StarLimit_ = _1.StarLimit_;
		GradeProtectTimes_ = _1.GradeProtectTimes_;
		NotApplyStar_ = _1.NotApplyStar_;
		BalanceList_ = _1.BalanceList_.Clone();
		ResPath_ = _1.ResPath_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleGradeInfo Clone()
	{
		return new ConfigDataGuildBattleGradeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildBattleGradeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattleGradeInfo _1)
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
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (StarLimit != _1.StarLimit)
		{
			return false;
		}
		if (GradeProtectTimes != _1.GradeProtectTimes)
		{
			return false;
		}
		if (NotApplyStar != _1.NotApplyStar)
		{
			return false;
		}
		if (!BalanceList_.Equals(_1.BalanceList_))
		{
			return false;
		}
		if (ResPath != _1.ResPath)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (Grade != GuildBattleGrade.GuildBattleGrade_Unknow)
		{
			num ^= Grade.GetHashCode();
		}
		if (StarLimit != 0)
		{
			num ^= StarLimit.GetHashCode();
		}
		if (GradeProtectTimes != 0)
		{
			num ^= GradeProtectTimes.GetHashCode();
		}
		if (NotApplyStar != 0)
		{
			num ^= NotApplyStar.GetHashCode();
		}
		num ^= BalanceList_.GetHashCode();
		if (ResPath.Length != 0)
		{
			num ^= ResPath.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (Grade != GuildBattleGrade.GuildBattleGrade_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Grade);
		}
		if (StarLimit != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(StarLimit);
		}
		if (GradeProtectTimes != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GradeProtectTimes);
		}
		if (NotApplyStar != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(NotApplyStar);
		}
		BalanceList_.WriteTo(_1, _repeated_BalanceList_codec);
		if (ResPath.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(ResPath);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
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
		if (Grade != GuildBattleGrade.GuildBattleGrade_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Grade);
		}
		if (StarLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarLimit);
		}
		if (GradeProtectTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GradeProtectTimes);
		}
		if (NotApplyStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NotApplyStar);
		}
		num += BalanceList_.CalculateSize(_repeated_BalanceList_codec);
		if (ResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResPath);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildBattleGradeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Grade != GuildBattleGrade.GuildBattleGrade_Unknow)
		{
			Grade = _1.Grade;
		}
		if (_1.StarLimit != 0)
		{
			StarLimit = _1.StarLimit;
		}
		if (_1.GradeProtectTimes != 0)
		{
			GradeProtectTimes = _1.GradeProtectTimes;
		}
		if (_1.NotApplyStar != 0)
		{
			NotApplyStar = _1.NotApplyStar;
		}
		if (BalanceList_ == CommonFields.DefaultInts)
		{
			BalanceList_ = CommonFields.TempInts;
			BalanceList_.Add(_1.BalanceList_);
			if (BalanceList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BalanceList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BalanceList_.Add(_1.BalanceList_);
		}
		if (_1.ResPath.Length != 0)
		{
			ResPath = _1.ResPath;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				Grade_ = (GuildBattleGrade)_1.ReadEnum();
				break;
			case 32u:
				StarLimit = _1.ReadInt32();
				break;
			case 40u:
				GradeProtectTimes = _1.ReadInt32();
				break;
			case 48u:
				NotApplyStar = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (BalanceList_ == CommonFields.DefaultInts)
				{
					BalanceList_ = CommonFields.TempInts;
					BalanceList_.AddEntriesFrom(_1, _repeated_BalanceList_codec);
					if (BalanceList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BalanceList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BalanceList_.AddEntriesFrom(_1, _repeated_BalanceList_codec);
				}
				break;
			case 66u:
				ResPath = string.Intern(_1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
