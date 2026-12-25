using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSimulationGameFameInfo : IMessage<ConfigDataSimulationGameFameInfo>, IMessage, IEquatable<ConfigDataSimulationGameFameInfo>, IDeepCloneable<ConfigDataSimulationGameFameInfo>
{
	public static Dictionary<int, List<ConfigDataSimulationGameFameInfo>> s_famesOfGroup = new Dictionary<int, List<ConfigDataSimulationGameFameInfo>>();

	private static readonly MessageParser<ConfigDataSimulationGameFameInfo> _parser = new MessageParser<ConfigDataSimulationGameFameInfo>(() => new ConfigDataSimulationGameFameInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int FamePointsFieldNumber = 5;

	private int FamePoints_;

	public const int InComeBaseFieldNumber = 6;

	private int InComeBase_;

	public const int GiftRateBaseFieldNumber = 7;

	private int GiftRateBase_;

	public const int GiftTimeFieldNumber = 8;

	private int GiftTime_;

	public const int GiftInComesFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_GiftInComes_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> GiftInComes_ = CommonFields.DefaultInts;

	public const int AudienceCountFieldNumber = 10;

	private int AudienceCount_;

	public const int AudienceStartTimeFieldNumber = 11;

	private int AudienceStartTime_;

	public const int AudienceEndTimeFieldNumber = 12;

	private int AudienceEndTime_;

	public const int EmotionStartTimeFieldNumber = 13;

	private int EmotionStartTime_;

	public const int EmotionEndTimeFieldNumber = 14;

	private int EmotionEndTime_;

	public const int EmotionsWeigthFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_EmotionsWeigth_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> EmotionsWeigth_ = CommonFields.DefaultInts;

	public const int EmotionsInComeWeigthFieldNumber = 16;

	private static readonly FieldCodec<int> _repeated_EmotionsInComeWeigth_codec = FieldCodec.ForInt32(130u);

	private RepeatedField<int> EmotionsInComeWeigth_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSimulationGameFameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSimulationGameFameInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FamePoints
	{
		get
		{
			return FamePoints_;
		}
		set
		{
			FamePoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InComeBase
	{
		get
		{
			return InComeBase_;
		}
		set
		{
			InComeBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiftRateBase
	{
		get
		{
			return GiftRateBase_;
		}
		set
		{
			GiftRateBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiftTime
	{
		get
		{
			return GiftTime_;
		}
		set
		{
			GiftTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GiftInComes => GiftInComes_;

	[DebuggerNonUserCode]
	public int AudienceCount
	{
		get
		{
			return AudienceCount_;
		}
		set
		{
			AudienceCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AudienceStartTime
	{
		get
		{
			return AudienceStartTime_;
		}
		set
		{
			AudienceStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AudienceEndTime
	{
		get
		{
			return AudienceEndTime_;
		}
		set
		{
			AudienceEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EmotionStartTime
	{
		get
		{
			return EmotionStartTime_;
		}
		set
		{
			EmotionStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EmotionEndTime
	{
		get
		{
			return EmotionEndTime_;
		}
		set
		{
			EmotionEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EmotionsWeigth => EmotionsWeigth_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EmotionsInComeWeigth => EmotionsInComeWeigth_;

	public bool IsMaxLevel()
	{
		List<ConfigDataSimulationGameFameInfo> fameLevelsOfGroupId = GetFameLevelsOfGroupId(GroupId);
		if (fameLevelsOfGroupId == null || fameLevelsOfGroupId.Count == 0)
		{
			return false;
		}
		ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo = fameLevelsOfGroupId.get_Item(fameLevelsOfGroupId.Count - 1);
		return Level >= configDataSimulationGameFameInfo.Level;
	}

	public static ConfigDataSimulationGameFameInfo GetNextLevel(ConfigDataSimulationGameFameInfo p1)
	{
		if (p1 == null || p1.IsMaxLevel())
		{
			return null;
		}
		List<ConfigDataSimulationGameFameInfo> fameLevelsOfGroupId = GetFameLevelsOfGroupId(p1.GroupId);
		if (fameLevelsOfGroupId == null)
		{
			return null;
		}
		foreach (ConfigDataSimulationGameFameInfo item in fameLevelsOfGroupId)
		{
			if (p1.Level < item.Level)
			{
				return item;
			}
		}
		return null;
	}

	public static ConfigDataSimulationGameFameInfo GetPreLevel(ConfigDataSimulationGameFameInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		List<ConfigDataSimulationGameFameInfo> fameLevelsOfGroupId = GetFameLevelsOfGroupId(p1.GroupId);
		if (fameLevelsOfGroupId == null)
		{
			return null;
		}
		int num = p1.Level - 1;
		foreach (ConfigDataSimulationGameFameInfo item in fameLevelsOfGroupId)
		{
			if (item.Level == num)
			{
				return item;
			}
		}
		return null;
	}

	public static List<ConfigDataSimulationGameFameInfo> GetFameLevelsOfGroupId(int p1)
	{
		List<ConfigDataSimulationGameFameInfo> value = null;
		if (!s_famesOfGroup.TryGetValue(p1, out value))
		{
			value = new List<ConfigDataSimulationGameFameInfo>();
		}
		return value;
	}

	public static void RegistFameInfo(ConfigDataSimulationGameFameInfo p1)
	{
		if (p1 != null)
		{
			if (!s_famesOfGroup.TryGetValue(p1.GroupId, out var value))
			{
				value = new List<ConfigDataSimulationGameFameInfo>();
				s_famesOfGroup.set_Item(p1.GroupId, value);
			}
			value.Add(p1);
			value.Sort((ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo, ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo2) => configDataSimulationGameFameInfo.Level - configDataSimulationGameFameInfo2.Level);
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameFameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameFameInfo(ConfigDataSimulationGameFameInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupId_ = p1.GroupId_;
		Level_ = p1.Level_;
		FamePoints_ = p1.FamePoints_;
		InComeBase_ = p1.InComeBase_;
		GiftRateBase_ = p1.GiftRateBase_;
		GiftTime_ = p1.GiftTime_;
		GiftInComes_ = p1.GiftInComes_.Clone();
		AudienceCount_ = p1.AudienceCount_;
		AudienceStartTime_ = p1.AudienceStartTime_;
		AudienceEndTime_ = p1.AudienceEndTime_;
		EmotionStartTime_ = p1.EmotionStartTime_;
		EmotionEndTime_ = p1.EmotionEndTime_;
		EmotionsWeigth_ = p1.EmotionsWeigth_.Clone();
		EmotionsInComeWeigth_ = p1.EmotionsInComeWeigth_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameFameInfo Clone()
	{
		return new ConfigDataSimulationGameFameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSimulationGameFameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSimulationGameFameInfo p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (FamePoints != p1.FamePoints)
		{
			return false;
		}
		if (InComeBase != p1.InComeBase)
		{
			return false;
		}
		if (GiftRateBase != p1.GiftRateBase)
		{
			return false;
		}
		if (GiftTime != p1.GiftTime)
		{
			return false;
		}
		if (!GiftInComes_.Equals(p1.GiftInComes_))
		{
			return false;
		}
		if (AudienceCount != p1.AudienceCount)
		{
			return false;
		}
		if (AudienceStartTime != p1.AudienceStartTime)
		{
			return false;
		}
		if (AudienceEndTime != p1.AudienceEndTime)
		{
			return false;
		}
		if (EmotionStartTime != p1.EmotionStartTime)
		{
			return false;
		}
		if (EmotionEndTime != p1.EmotionEndTime)
		{
			return false;
		}
		if (!EmotionsWeigth_.Equals(p1.EmotionsWeigth_))
		{
			return false;
		}
		if (!EmotionsInComeWeigth_.Equals(p1.EmotionsInComeWeigth_))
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (FamePoints != 0)
		{
			num ^= FamePoints.GetHashCode();
		}
		if (InComeBase != 0)
		{
			num ^= InComeBase.GetHashCode();
		}
		if (GiftRateBase != 0)
		{
			num ^= GiftRateBase.GetHashCode();
		}
		if (GiftTime != 0)
		{
			num ^= GiftTime.GetHashCode();
		}
		num ^= GiftInComes_.GetHashCode();
		if (AudienceCount != 0)
		{
			num ^= AudienceCount.GetHashCode();
		}
		if (AudienceStartTime != 0)
		{
			num ^= AudienceStartTime.GetHashCode();
		}
		if (AudienceEndTime != 0)
		{
			num ^= AudienceEndTime.GetHashCode();
		}
		if (EmotionStartTime != 0)
		{
			num ^= EmotionStartTime.GetHashCode();
		}
		if (EmotionEndTime != 0)
		{
			num ^= EmotionEndTime.GetHashCode();
		}
		num ^= EmotionsWeigth_.GetHashCode();
		num ^= EmotionsInComeWeigth_.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		if (FamePoints != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FamePoints);
		}
		if (InComeBase != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(InComeBase);
		}
		if (GiftRateBase != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(GiftRateBase);
		}
		if (GiftTime != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(GiftTime);
		}
		GiftInComes_.WriteTo(p1, _repeated_GiftInComes_codec);
		if (AudienceCount != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(AudienceCount);
		}
		if (AudienceStartTime != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(AudienceStartTime);
		}
		if (AudienceEndTime != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(AudienceEndTime);
		}
		if (EmotionStartTime != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(EmotionStartTime);
		}
		if (EmotionEndTime != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(EmotionEndTime);
		}
		EmotionsWeigth_.WriteTo(p1, _repeated_EmotionsWeigth_codec);
		EmotionsInComeWeigth_.WriteTo(p1, _repeated_EmotionsInComeWeigth_codec);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (FamePoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FamePoints);
		}
		if (InComeBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InComeBase);
		}
		if (GiftRateBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiftRateBase);
		}
		if (GiftTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiftTime);
		}
		num += GiftInComes_.CalculateSize(_repeated_GiftInComes_codec);
		if (AudienceCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AudienceCount);
		}
		if (AudienceStartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AudienceStartTime);
		}
		if (AudienceEndTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AudienceEndTime);
		}
		if (EmotionStartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EmotionStartTime);
		}
		if (EmotionEndTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EmotionEndTime);
		}
		num += EmotionsWeigth_.CalculateSize(_repeated_EmotionsWeigth_codec);
		num += EmotionsInComeWeigth_.CalculateSize(_repeated_EmotionsInComeWeigth_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSimulationGameFameInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.FamePoints != 0)
		{
			FamePoints = p1.FamePoints;
		}
		if (p1.InComeBase != 0)
		{
			InComeBase = p1.InComeBase;
		}
		if (p1.GiftRateBase != 0)
		{
			GiftRateBase = p1.GiftRateBase;
		}
		if (p1.GiftTime != 0)
		{
			GiftTime = p1.GiftTime;
		}
		if (GiftInComes_ == CommonFields.DefaultInts)
		{
			GiftInComes_ = CommonFields.TempInts;
			GiftInComes_.Add(p1.GiftInComes_);
			if (GiftInComes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GiftInComes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GiftInComes_.Add(p1.GiftInComes_);
		}
		if (p1.AudienceCount != 0)
		{
			AudienceCount = p1.AudienceCount;
		}
		if (p1.AudienceStartTime != 0)
		{
			AudienceStartTime = p1.AudienceStartTime;
		}
		if (p1.AudienceEndTime != 0)
		{
			AudienceEndTime = p1.AudienceEndTime;
		}
		if (p1.EmotionStartTime != 0)
		{
			EmotionStartTime = p1.EmotionStartTime;
		}
		if (p1.EmotionEndTime != 0)
		{
			EmotionEndTime = p1.EmotionEndTime;
		}
		if (EmotionsWeigth_ == CommonFields.DefaultInts)
		{
			EmotionsWeigth_ = CommonFields.TempInts;
			EmotionsWeigth_.Add(p1.EmotionsWeigth_);
			if (EmotionsWeigth_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EmotionsWeigth_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EmotionsWeigth_.Add(p1.EmotionsWeigth_);
		}
		if (EmotionsInComeWeigth_ == CommonFields.DefaultInts)
		{
			EmotionsInComeWeigth_ = CommonFields.TempInts;
			EmotionsInComeWeigth_.Add(p1.EmotionsInComeWeigth_);
			if (EmotionsInComeWeigth_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EmotionsInComeWeigth_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EmotionsInComeWeigth_.Add(p1.EmotionsInComeWeigth_);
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
				GroupId = p1.ReadInt32();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
				FamePoints = p1.ReadInt32();
				break;
			case 48u:
				InComeBase = p1.ReadInt32();
				break;
			case 56u:
				GiftRateBase = p1.ReadInt32();
				break;
			case 64u:
				GiftTime = p1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (GiftInComes_ == CommonFields.DefaultInts)
				{
					GiftInComes_ = CommonFields.TempInts;
					GiftInComes_.AddEntriesFrom(p1, _repeated_GiftInComes_codec);
					if (GiftInComes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GiftInComes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GiftInComes_.AddEntriesFrom(p1, _repeated_GiftInComes_codec);
				}
				break;
			case 80u:
				AudienceCount = p1.ReadInt32();
				break;
			case 88u:
				AudienceStartTime = p1.ReadInt32();
				break;
			case 96u:
				AudienceEndTime = p1.ReadInt32();
				break;
			case 104u:
				EmotionStartTime = p1.ReadInt32();
				break;
			case 112u:
				EmotionEndTime = p1.ReadInt32();
				break;
			case 120u:
			case 122u:
				if (EmotionsWeigth_ == CommonFields.DefaultInts)
				{
					EmotionsWeigth_ = CommonFields.TempInts;
					EmotionsWeigth_.AddEntriesFrom(p1, _repeated_EmotionsWeigth_codec);
					if (EmotionsWeigth_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EmotionsWeigth_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EmotionsWeigth_.AddEntriesFrom(p1, _repeated_EmotionsWeigth_codec);
				}
				break;
			case 128u:
			case 130u:
				if (EmotionsInComeWeigth_ == CommonFields.DefaultInts)
				{
					EmotionsInComeWeigth_ = CommonFields.TempInts;
					EmotionsInComeWeigth_.AddEntriesFrom(p1, _repeated_EmotionsInComeWeigth_codec);
					if (EmotionsInComeWeigth_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EmotionsInComeWeigth_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EmotionsInComeWeigth_.AddEntriesFrom(p1, _repeated_EmotionsInComeWeigth_codec);
				}
				break;
			}
		}
	}
}
