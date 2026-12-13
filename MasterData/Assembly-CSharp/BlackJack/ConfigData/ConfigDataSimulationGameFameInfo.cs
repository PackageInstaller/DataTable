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

	public static ConfigDataSimulationGameFameInfo GetNextLevel(ConfigDataSimulationGameFameInfo _1)
	{
		if (_1 == null || _1.IsMaxLevel())
		{
			return null;
		}
		List<ConfigDataSimulationGameFameInfo> fameLevelsOfGroupId = GetFameLevelsOfGroupId(_1.GroupId);
		if (fameLevelsOfGroupId == null)
		{
			return null;
		}
		foreach (ConfigDataSimulationGameFameInfo item in fameLevelsOfGroupId)
		{
			if (_1.Level < item.Level)
			{
				return item;
			}
		}
		return null;
	}

	public static ConfigDataSimulationGameFameInfo GetPreLevel(ConfigDataSimulationGameFameInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		List<ConfigDataSimulationGameFameInfo> fameLevelsOfGroupId = GetFameLevelsOfGroupId(_1.GroupId);
		if (fameLevelsOfGroupId == null)
		{
			return null;
		}
		int num = _1.Level - 1;
		foreach (ConfigDataSimulationGameFameInfo item in fameLevelsOfGroupId)
		{
			if (item.Level == num)
			{
				return item;
			}
		}
		return null;
	}

	public static List<ConfigDataSimulationGameFameInfo> GetFameLevelsOfGroupId(int _1)
	{
		List<ConfigDataSimulationGameFameInfo> value = null;
		if (!s_famesOfGroup.TryGetValue(_1, out value))
		{
			value = new List<ConfigDataSimulationGameFameInfo>();
		}
		return value;
	}

	public static void RegistFameInfo(ConfigDataSimulationGameFameInfo _1)
	{
		if (_1 != null)
		{
			if (!s_famesOfGroup.TryGetValue(_1.GroupId, out var value))
			{
				value = new List<ConfigDataSimulationGameFameInfo>();
				s_famesOfGroup.set_Item(_1.GroupId, value);
			}
			value.Add(_1);
			value.Sort((ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo, ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo2) => configDataSimulationGameFameInfo.Level - configDataSimulationGameFameInfo2.Level);
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameFameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameFameInfo(ConfigDataSimulationGameFameInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupId_ = _1.GroupId_;
		Level_ = _1.Level_;
		FamePoints_ = _1.FamePoints_;
		InComeBase_ = _1.InComeBase_;
		GiftRateBase_ = _1.GiftRateBase_;
		GiftTime_ = _1.GiftTime_;
		GiftInComes_ = _1.GiftInComes_.Clone();
		AudienceCount_ = _1.AudienceCount_;
		AudienceStartTime_ = _1.AudienceStartTime_;
		AudienceEndTime_ = _1.AudienceEndTime_;
		EmotionStartTime_ = _1.EmotionStartTime_;
		EmotionEndTime_ = _1.EmotionEndTime_;
		EmotionsWeigth_ = _1.EmotionsWeigth_.Clone();
		EmotionsInComeWeigth_ = _1.EmotionsInComeWeigth_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameFameInfo Clone()
	{
		return new ConfigDataSimulationGameFameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSimulationGameFameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSimulationGameFameInfo _1)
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
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (FamePoints != _1.FamePoints)
		{
			return false;
		}
		if (InComeBase != _1.InComeBase)
		{
			return false;
		}
		if (GiftRateBase != _1.GiftRateBase)
		{
			return false;
		}
		if (GiftTime != _1.GiftTime)
		{
			return false;
		}
		if (!GiftInComes_.Equals(_1.GiftInComes_))
		{
			return false;
		}
		if (AudienceCount != _1.AudienceCount)
		{
			return false;
		}
		if (AudienceStartTime != _1.AudienceStartTime)
		{
			return false;
		}
		if (AudienceEndTime != _1.AudienceEndTime)
		{
			return false;
		}
		if (EmotionStartTime != _1.EmotionStartTime)
		{
			return false;
		}
		if (EmotionEndTime != _1.EmotionEndTime)
		{
			return false;
		}
		if (!EmotionsWeigth_.Equals(_1.EmotionsWeigth_))
		{
			return false;
		}
		if (!EmotionsInComeWeigth_.Equals(_1.EmotionsInComeWeigth_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GroupId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (FamePoints != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FamePoints);
		}
		if (InComeBase != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(InComeBase);
		}
		if (GiftRateBase != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(GiftRateBase);
		}
		if (GiftTime != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(GiftTime);
		}
		GiftInComes_.WriteTo(_1, _repeated_GiftInComes_codec);
		if (AudienceCount != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(AudienceCount);
		}
		if (AudienceStartTime != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(AudienceStartTime);
		}
		if (AudienceEndTime != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(AudienceEndTime);
		}
		if (EmotionStartTime != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(EmotionStartTime);
		}
		if (EmotionEndTime != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(EmotionEndTime);
		}
		EmotionsWeigth_.WriteTo(_1, _repeated_EmotionsWeigth_codec);
		EmotionsInComeWeigth_.WriteTo(_1, _repeated_EmotionsInComeWeigth_codec);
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
	public void MergeFrom(ConfigDataSimulationGameFameInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GroupId != 0)
		{
			GroupId = _1.GroupId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.FamePoints != 0)
		{
			FamePoints = _1.FamePoints;
		}
		if (_1.InComeBase != 0)
		{
			InComeBase = _1.InComeBase;
		}
		if (_1.GiftRateBase != 0)
		{
			GiftRateBase = _1.GiftRateBase;
		}
		if (_1.GiftTime != 0)
		{
			GiftTime = _1.GiftTime;
		}
		if (GiftInComes_ == CommonFields.DefaultInts)
		{
			GiftInComes_ = CommonFields.TempInts;
			GiftInComes_.Add(_1.GiftInComes_);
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
			GiftInComes_.Add(_1.GiftInComes_);
		}
		if (_1.AudienceCount != 0)
		{
			AudienceCount = _1.AudienceCount;
		}
		if (_1.AudienceStartTime != 0)
		{
			AudienceStartTime = _1.AudienceStartTime;
		}
		if (_1.AudienceEndTime != 0)
		{
			AudienceEndTime = _1.AudienceEndTime;
		}
		if (_1.EmotionStartTime != 0)
		{
			EmotionStartTime = _1.EmotionStartTime;
		}
		if (_1.EmotionEndTime != 0)
		{
			EmotionEndTime = _1.EmotionEndTime;
		}
		if (EmotionsWeigth_ == CommonFields.DefaultInts)
		{
			EmotionsWeigth_ = CommonFields.TempInts;
			EmotionsWeigth_.Add(_1.EmotionsWeigth_);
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
			EmotionsWeigth_.Add(_1.EmotionsWeigth_);
		}
		if (EmotionsInComeWeigth_ == CommonFields.DefaultInts)
		{
			EmotionsInComeWeigth_ = CommonFields.TempInts;
			EmotionsInComeWeigth_.Add(_1.EmotionsInComeWeigth_);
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
			EmotionsInComeWeigth_.Add(_1.EmotionsInComeWeigth_);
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
				GroupId = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
				FamePoints = _1.ReadInt32();
				break;
			case 48u:
				InComeBase = _1.ReadInt32();
				break;
			case 56u:
				GiftRateBase = _1.ReadInt32();
				break;
			case 64u:
				GiftTime = _1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (GiftInComes_ == CommonFields.DefaultInts)
				{
					GiftInComes_ = CommonFields.TempInts;
					GiftInComes_.AddEntriesFrom(_1, _repeated_GiftInComes_codec);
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
					GiftInComes_.AddEntriesFrom(_1, _repeated_GiftInComes_codec);
				}
				break;
			case 80u:
				AudienceCount = _1.ReadInt32();
				break;
			case 88u:
				AudienceStartTime = _1.ReadInt32();
				break;
			case 96u:
				AudienceEndTime = _1.ReadInt32();
				break;
			case 104u:
				EmotionStartTime = _1.ReadInt32();
				break;
			case 112u:
				EmotionEndTime = _1.ReadInt32();
				break;
			case 120u:
			case 122u:
				if (EmotionsWeigth_ == CommonFields.DefaultInts)
				{
					EmotionsWeigth_ = CommonFields.TempInts;
					EmotionsWeigth_.AddEntriesFrom(_1, _repeated_EmotionsWeigth_codec);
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
					EmotionsWeigth_.AddEntriesFrom(_1, _repeated_EmotionsWeigth_codec);
				}
				break;
			case 128u:
			case 130u:
				if (EmotionsInComeWeigth_ == CommonFields.DefaultInts)
				{
					EmotionsInComeWeigth_ = CommonFields.TempInts;
					EmotionsInComeWeigth_.AddEntriesFrom(_1, _repeated_EmotionsInComeWeigth_codec);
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
					EmotionsInComeWeigth_.AddEntriesFrom(_1, _repeated_EmotionsInComeWeigth_codec);
				}
				break;
			}
		}
	}
}
