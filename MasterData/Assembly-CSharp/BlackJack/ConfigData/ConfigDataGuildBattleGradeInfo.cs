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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleGradeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleGradeInfo(ConfigDataGuildBattleGradeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Grade_ = p1.Grade_;
		StarLimit_ = p1.StarLimit_;
		GradeProtectTimes_ = p1.GradeProtectTimes_;
		NotApplyStar_ = p1.NotApplyStar_;
		BalanceList_ = p1.BalanceList_.Clone();
		ResPath_ = p1.ResPath_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleGradeInfo Clone()
	{
		return new ConfigDataGuildBattleGradeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildBattleGradeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattleGradeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (StarLimit != p1.StarLimit)
		{
			return false;
		}
		if (GradeProtectTimes != p1.GradeProtectTimes)
		{
			return false;
		}
		if (NotApplyStar != p1.NotApplyStar)
		{
			return false;
		}
		if (!BalanceList_.Equals(p1.BalanceList_))
		{
			return false;
		}
		if (ResPath != p1.ResPath)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Grade != GuildBattleGrade.GuildBattleGrade_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Grade);
		}
		if (StarLimit != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(StarLimit);
		}
		if (GradeProtectTimes != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GradeProtectTimes);
		}
		if (NotApplyStar != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(NotApplyStar);
		}
		BalanceList_.WriteTo(p1, _repeated_BalanceList_codec);
		if (ResPath.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(ResPath);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataGuildBattleGradeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Grade != GuildBattleGrade.GuildBattleGrade_Unknow)
		{
			Grade = p1.Grade;
		}
		if (p1.StarLimit != 0)
		{
			StarLimit = p1.StarLimit;
		}
		if (p1.GradeProtectTimes != 0)
		{
			GradeProtectTimes = p1.GradeProtectTimes;
		}
		if (p1.NotApplyStar != 0)
		{
			NotApplyStar = p1.NotApplyStar;
		}
		if (BalanceList_ == CommonFields.DefaultInts)
		{
			BalanceList_ = CommonFields.TempInts;
			BalanceList_.Add(p1.BalanceList_);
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
			BalanceList_.Add(p1.BalanceList_);
		}
		if (p1.ResPath.Length != 0)
		{
			ResPath = p1.ResPath;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				Grade_ = (GuildBattleGrade)p1.ReadEnum();
				break;
			case 32u:
				StarLimit = p1.ReadInt32();
				break;
			case 40u:
				GradeProtectTimes = p1.ReadInt32();
				break;
			case 48u:
				NotApplyStar = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (BalanceList_ == CommonFields.DefaultInts)
				{
					BalanceList_ = CommonFields.TempInts;
					BalanceList_.AddEntriesFrom(p1, _repeated_BalanceList_codec);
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
					BalanceList_.AddEntriesFrom(p1, _repeated_BalanceList_codec);
				}
				break;
			case 66u:
				ResPath = string.Intern(p1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
