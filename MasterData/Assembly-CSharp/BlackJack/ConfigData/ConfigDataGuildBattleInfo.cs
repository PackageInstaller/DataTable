using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildBattleInfo : IMessage<ConfigDataGuildBattleInfo>, IMessage, IEquatable<ConfigDataGuildBattleInfo>, IDeepCloneable<ConfigDataGuildBattleInfo>
{
	public DateTime StartTime;

	public DateTime FinishTime;

	public DateTime ApplyStartTime;

	public DateTime ApplyFinishTime;

	public DateTime MatchStartTime;

	public DateTime DeployStartTime;

	public DateTime DeployFinishTime;

	public DateTime Battle1StartTime;

	public DateTime Battle2StartTime;

	public DateTime Battle3StartTime;

	public DateTime Battle4StartTime;

	public DateTime BalanceStartTime;

	private static readonly MessageParser<ConfigDataGuildBattleInfo> _parser = new MessageParser<ConfigDataGuildBattleInfo>(() => new ConfigDataGuildBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SeasonIdFieldNumber = 3;

	private int SeasonId_;

	public const int StrStartTimeFieldNumber = 4;

	private string StrStartTime_ = "";

	public const int SSFinishTimeFieldNumber = 5;

	private int SSFinishTime_;

	public const int SSApplyStartTimeFieldNumber = 6;

	private int SSApplyStartTime_;

	public const int SSApplyFinishTimeFieldNumber = 7;

	private int SSApplyFinishTime_;

	public const int SSMatchStartTimeFieldNumber = 8;

	private int SSMatchStartTime_;

	public const int SSDeployStartTimeFieldNumber = 9;

	private int SSDeployStartTime_;

	public const int SSDeployFinishTimeFieldNumber = 10;

	private int SSDeployFinishTime_;

	public const int SSBattle1StartTimeFieldNumber = 11;

	private int SSBattle1StartTime_;

	public const int SSBattle2StartTimeFieldNumber = 12;

	private int SSBattle2StartTime_;

	public const int SSBattle3StartTimeFieldNumber = 13;

	private int SSBattle3StartTime_;

	public const int SSBattle4StartTimeFieldNumber = 14;

	private int SSBattle4StartTime_;

	public const int SSBalanceStartTimeFieldNumber = 15;

	private int SSBalanceStartTime_;

	public const int HeroLevelDebuffFieldNumber = 16;

	private static readonly FieldCodec<int> _repeated_HeroLevelDebuff_codec = FieldCodec.ForInt32(130u);

	private RepeatedField<int> HeroLevelDebuff_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildBattleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StrStartTime
	{
		get
		{
			return StrStartTime_;
		}
		set
		{
			StrStartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SSFinishTime
	{
		get
		{
			return SSFinishTime_;
		}
		set
		{
			SSFinishTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SSApplyStartTime
	{
		get
		{
			return SSApplyStartTime_;
		}
		set
		{
			SSApplyStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SSApplyFinishTime
	{
		get
		{
			return SSApplyFinishTime_;
		}
		set
		{
			SSApplyFinishTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SSMatchStartTime
	{
		get
		{
			return SSMatchStartTime_;
		}
		set
		{
			SSMatchStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SSDeployStartTime
	{
		get
		{
			return SSDeployStartTime_;
		}
		set
		{
			SSDeployStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SSDeployFinishTime
	{
		get
		{
			return SSDeployFinishTime_;
		}
		set
		{
			SSDeployFinishTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SSBattle1StartTime
	{
		get
		{
			return SSBattle1StartTime_;
		}
		set
		{
			SSBattle1StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SSBattle2StartTime
	{
		get
		{
			return SSBattle2StartTime_;
		}
		set
		{
			SSBattle2StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SSBattle3StartTime
	{
		get
		{
			return SSBattle3StartTime_;
		}
		set
		{
			SSBattle3StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SSBattle4StartTime
	{
		get
		{
			return SSBattle4StartTime_;
		}
		set
		{
			SSBattle4StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SSBalanceStartTime
	{
		get
		{
			return SSBalanceStartTime_;
		}
		set
		{
			SSBalanceStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HeroLevelDebuff => HeroLevelDebuff_;

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleInfo(ConfigDataGuildBattleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SeasonId_ = p1.SeasonId_;
		StrStartTime_ = p1.StrStartTime_;
		SSFinishTime_ = p1.SSFinishTime_;
		SSApplyStartTime_ = p1.SSApplyStartTime_;
		SSApplyFinishTime_ = p1.SSApplyFinishTime_;
		SSMatchStartTime_ = p1.SSMatchStartTime_;
		SSDeployStartTime_ = p1.SSDeployStartTime_;
		SSDeployFinishTime_ = p1.SSDeployFinishTime_;
		SSBattle1StartTime_ = p1.SSBattle1StartTime_;
		SSBattle2StartTime_ = p1.SSBattle2StartTime_;
		SSBattle3StartTime_ = p1.SSBattle3StartTime_;
		SSBattle4StartTime_ = p1.SSBattle4StartTime_;
		SSBalanceStartTime_ = p1.SSBalanceStartTime_;
		HeroLevelDebuff_ = p1.HeroLevelDebuff_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleInfo Clone()
	{
		return new ConfigDataGuildBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattleInfo p1)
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
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		if (StrStartTime != p1.StrStartTime)
		{
			return false;
		}
		if (SSFinishTime != p1.SSFinishTime)
		{
			return false;
		}
		if (SSApplyStartTime != p1.SSApplyStartTime)
		{
			return false;
		}
		if (SSApplyFinishTime != p1.SSApplyFinishTime)
		{
			return false;
		}
		if (SSMatchStartTime != p1.SSMatchStartTime)
		{
			return false;
		}
		if (SSDeployStartTime != p1.SSDeployStartTime)
		{
			return false;
		}
		if (SSDeployFinishTime != p1.SSDeployFinishTime)
		{
			return false;
		}
		if (SSBattle1StartTime != p1.SSBattle1StartTime)
		{
			return false;
		}
		if (SSBattle2StartTime != p1.SSBattle2StartTime)
		{
			return false;
		}
		if (SSBattle3StartTime != p1.SSBattle3StartTime)
		{
			return false;
		}
		if (SSBattle4StartTime != p1.SSBattle4StartTime)
		{
			return false;
		}
		if (SSBalanceStartTime != p1.SSBalanceStartTime)
		{
			return false;
		}
		if (!HeroLevelDebuff_.Equals(p1.HeroLevelDebuff_))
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
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (StrStartTime.Length != 0)
		{
			num ^= StrStartTime.GetHashCode();
		}
		if (SSFinishTime != 0)
		{
			num ^= SSFinishTime.GetHashCode();
		}
		if (SSApplyStartTime != 0)
		{
			num ^= SSApplyStartTime.GetHashCode();
		}
		if (SSApplyFinishTime != 0)
		{
			num ^= SSApplyFinishTime.GetHashCode();
		}
		if (SSMatchStartTime != 0)
		{
			num ^= SSMatchStartTime.GetHashCode();
		}
		if (SSDeployStartTime != 0)
		{
			num ^= SSDeployStartTime.GetHashCode();
		}
		if (SSDeployFinishTime != 0)
		{
			num ^= SSDeployFinishTime.GetHashCode();
		}
		if (SSBattle1StartTime != 0)
		{
			num ^= SSBattle1StartTime.GetHashCode();
		}
		if (SSBattle2StartTime != 0)
		{
			num ^= SSBattle2StartTime.GetHashCode();
		}
		if (SSBattle3StartTime != 0)
		{
			num ^= SSBattle3StartTime.GetHashCode();
		}
		if (SSBattle4StartTime != 0)
		{
			num ^= SSBattle4StartTime.GetHashCode();
		}
		if (SSBalanceStartTime != 0)
		{
			num ^= SSBalanceStartTime.GetHashCode();
		}
		num ^= HeroLevelDebuff_.GetHashCode();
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
		if (SeasonId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SeasonId);
		}
		if (StrStartTime.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(StrStartTime);
		}
		if (SSFinishTime != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SSFinishTime);
		}
		if (SSApplyStartTime != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SSApplyStartTime);
		}
		if (SSApplyFinishTime != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SSApplyFinishTime);
		}
		if (SSMatchStartTime != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SSMatchStartTime);
		}
		if (SSDeployStartTime != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SSDeployStartTime);
		}
		if (SSDeployFinishTime != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(SSDeployFinishTime);
		}
		if (SSBattle1StartTime != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(SSBattle1StartTime);
		}
		if (SSBattle2StartTime != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(SSBattle2StartTime);
		}
		if (SSBattle3StartTime != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(SSBattle3StartTime);
		}
		if (SSBattle4StartTime != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(SSBattle4StartTime);
		}
		if (SSBalanceStartTime != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(SSBalanceStartTime);
		}
		HeroLevelDebuff_.WriteTo(p1, _repeated_HeroLevelDebuff_codec);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (StrStartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StrStartTime);
		}
		if (SSFinishTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SSFinishTime);
		}
		if (SSApplyStartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SSApplyStartTime);
		}
		if (SSApplyFinishTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SSApplyFinishTime);
		}
		if (SSMatchStartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SSMatchStartTime);
		}
		if (SSDeployStartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SSDeployStartTime);
		}
		if (SSDeployFinishTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SSDeployFinishTime);
		}
		if (SSBattle1StartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SSBattle1StartTime);
		}
		if (SSBattle2StartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SSBattle2StartTime);
		}
		if (SSBattle3StartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SSBattle3StartTime);
		}
		if (SSBattle4StartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SSBattle4StartTime);
		}
		if (SSBalanceStartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SSBalanceStartTime);
		}
		num += HeroLevelDebuff_.CalculateSize(_repeated_HeroLevelDebuff_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildBattleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SeasonId != 0)
		{
			SeasonId = p1.SeasonId;
		}
		if (p1.StrStartTime.Length != 0)
		{
			StrStartTime = p1.StrStartTime;
		}
		if (p1.SSFinishTime != 0)
		{
			SSFinishTime = p1.SSFinishTime;
		}
		if (p1.SSApplyStartTime != 0)
		{
			SSApplyStartTime = p1.SSApplyStartTime;
		}
		if (p1.SSApplyFinishTime != 0)
		{
			SSApplyFinishTime = p1.SSApplyFinishTime;
		}
		if (p1.SSMatchStartTime != 0)
		{
			SSMatchStartTime = p1.SSMatchStartTime;
		}
		if (p1.SSDeployStartTime != 0)
		{
			SSDeployStartTime = p1.SSDeployStartTime;
		}
		if (p1.SSDeployFinishTime != 0)
		{
			SSDeployFinishTime = p1.SSDeployFinishTime;
		}
		if (p1.SSBattle1StartTime != 0)
		{
			SSBattle1StartTime = p1.SSBattle1StartTime;
		}
		if (p1.SSBattle2StartTime != 0)
		{
			SSBattle2StartTime = p1.SSBattle2StartTime;
		}
		if (p1.SSBattle3StartTime != 0)
		{
			SSBattle3StartTime = p1.SSBattle3StartTime;
		}
		if (p1.SSBattle4StartTime != 0)
		{
			SSBattle4StartTime = p1.SSBattle4StartTime;
		}
		if (p1.SSBalanceStartTime != 0)
		{
			SSBalanceStartTime = p1.SSBalanceStartTime;
		}
		if (HeroLevelDebuff_ == CommonFields.DefaultInts)
		{
			HeroLevelDebuff_ = CommonFields.TempInts;
			HeroLevelDebuff_.Add(p1.HeroLevelDebuff_);
			if (HeroLevelDebuff_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HeroLevelDebuff_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HeroLevelDebuff_.Add(p1.HeroLevelDebuff_);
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
				SeasonId = p1.ReadInt32();
				break;
			case 34u:
				StrStartTime = string.Intern(p1.ReadString());
				break;
			case 40u:
				SSFinishTime = p1.ReadInt32();
				break;
			case 48u:
				SSApplyStartTime = p1.ReadInt32();
				break;
			case 56u:
				SSApplyFinishTime = p1.ReadInt32();
				break;
			case 64u:
				SSMatchStartTime = p1.ReadInt32();
				break;
			case 72u:
				SSDeployStartTime = p1.ReadInt32();
				break;
			case 80u:
				SSDeployFinishTime = p1.ReadInt32();
				break;
			case 88u:
				SSBattle1StartTime = p1.ReadInt32();
				break;
			case 96u:
				SSBattle2StartTime = p1.ReadInt32();
				break;
			case 104u:
				SSBattle3StartTime = p1.ReadInt32();
				break;
			case 112u:
				SSBattle4StartTime = p1.ReadInt32();
				break;
			case 120u:
				SSBalanceStartTime = p1.ReadInt32();
				break;
			case 128u:
			case 130u:
				if (HeroLevelDebuff_ == CommonFields.DefaultInts)
				{
					HeroLevelDebuff_ = CommonFields.TempInts;
					HeroLevelDebuff_.AddEntriesFrom(p1, _repeated_HeroLevelDebuff_codec);
					if (HeroLevelDebuff_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HeroLevelDebuff_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HeroLevelDebuff_.AddEntriesFrom(p1, _repeated_HeroLevelDebuff_codec);
				}
				break;
			}
		}
	}
}
