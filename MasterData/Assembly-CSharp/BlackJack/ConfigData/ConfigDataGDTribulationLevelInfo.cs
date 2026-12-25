using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationLevelInfo : IMessage<ConfigDataGDTribulationLevelInfo>, IMessage, IEquatable<ConfigDataGDTribulationLevelInfo>, IDeepCloneable<ConfigDataGDTribulationLevelInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationLevelInfo> _parser = new MessageParser<ConfigDataGDTribulationLevelInfo>(() => new ConfigDataGDTribulationLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelTypeFieldNumber = 3;

	private GDTribulationLevelType LevelType_;

	public const int PreLevelIDFieldNumber = 4;

	private int PreLevelID_;

	public const int StartWeeksFieldNumber = 5;

	private int StartWeeks_;

	public const int MapDummyNameFieldNumber = 6;

	private string MapDummyName_ = "";

	public const int ResidentCompensationFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ResidentCompensation_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> ResidentCompensation_ = CommonFields.DefaultInts;

	public const int ScaleParamFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_ScaleParam_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> ScaleParam_ = CommonFields.DefaultInts;

	public const int MapIndexFieldNumber = 9;

	private int MapIndex_;

	public const int LeaderFormationPosFieldNumber = 10;

	private int LeaderFormationPos_;

	public const int TDJourneyNameStrKeyFieldNumber = 11;

	private string TDJourneyNameStrKey_ = "";

	public int EntryId { get; set; }

	public ConfigDataGDTribulationDialogInfo DialogInfo { get; set; }

	public ConfigDataGDTribulationNormalBattleInfo NormalBattleInfo { get; set; }

	public ConfigDataGDTribulationChallengeBattleInfo ChallengeBattleInfo { get; set; }

	public ConfigDataGDTribulationBossBattleInfo BossBattleInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GDTribulationLevelType LevelType
	{
		get
		{
			return LevelType_;
		}
		set
		{
			LevelType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreLevelID
	{
		get
		{
			return PreLevelID_;
		}
		set
		{
			PreLevelID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartWeeks
	{
		get
		{
			return StartWeeks_;
		}
		set
		{
			StartWeeks_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MapDummyName
	{
		get
		{
			return MapDummyName_;
		}
		set
		{
			MapDummyName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ResidentCompensation => ResidentCompensation_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ScaleParam => ScaleParam_;

	[DebuggerNonUserCode]
	public int MapIndex
	{
		get
		{
			return MapIndex_;
		}
		set
		{
			MapIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LeaderFormationPos
	{
		get
		{
			return LeaderFormationPos_;
		}
		set
		{
			LeaderFormationPos_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TDJourneyNameStrKey
	{
		get
		{
			return TDJourneyNameStrKey_;
		}
		set
		{
			TDJourneyNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TDJourneyName => ConfigDataUtils._0024Shb(TDJourneyNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLevelInfo(ConfigDataGDTribulationLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelType_ = p1.LevelType_;
		PreLevelID_ = p1.PreLevelID_;
		StartWeeks_ = p1.StartWeeks_;
		MapDummyName_ = p1.MapDummyName_;
		ResidentCompensation_ = p1.ResidentCompensation_.Clone();
		ScaleParam_ = p1.ScaleParam_.Clone();
		MapIndex_ = p1.MapIndex_;
		LeaderFormationPos_ = p1.LeaderFormationPos_;
		TDJourneyNameStrKey_ = p1.TDJourneyNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLevelInfo Clone()
	{
		return new ConfigDataGDTribulationLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationLevelInfo p1)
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
		if (LevelType != p1.LevelType)
		{
			return false;
		}
		if (PreLevelID != p1.PreLevelID)
		{
			return false;
		}
		if (StartWeeks != p1.StartWeeks)
		{
			return false;
		}
		if (MapDummyName != p1.MapDummyName)
		{
			return false;
		}
		if (!ResidentCompensation_.Equals(p1.ResidentCompensation_))
		{
			return false;
		}
		if (!ScaleParam_.Equals(p1.ScaleParam_))
		{
			return false;
		}
		if (MapIndex != p1.MapIndex)
		{
			return false;
		}
		if (LeaderFormationPos != p1.LeaderFormationPos)
		{
			return false;
		}
		if (TDJourneyNameStrKey != p1.TDJourneyNameStrKey)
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
		if (LevelType != GDTribulationLevelType.GDTribulationLevelType_Unknow)
		{
			num ^= LevelType.GetHashCode();
		}
		if (PreLevelID != 0)
		{
			num ^= PreLevelID.GetHashCode();
		}
		if (StartWeeks != 0)
		{
			num ^= StartWeeks.GetHashCode();
		}
		if (MapDummyName.Length != 0)
		{
			num ^= MapDummyName.GetHashCode();
		}
		num ^= ResidentCompensation_.GetHashCode();
		num ^= ScaleParam_.GetHashCode();
		if (MapIndex != 0)
		{
			num ^= MapIndex.GetHashCode();
		}
		if (LeaderFormationPos != 0)
		{
			num ^= LeaderFormationPos.GetHashCode();
		}
		if (TDJourneyNameStrKey.Length != 0)
		{
			num ^= TDJourneyNameStrKey.GetHashCode();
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
		if (LevelType != GDTribulationLevelType.GDTribulationLevelType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)LevelType);
		}
		if (PreLevelID != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PreLevelID);
		}
		if (StartWeeks != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(StartWeeks);
		}
		if (MapDummyName.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(MapDummyName);
		}
		ResidentCompensation_.WriteTo(p1, _repeated_ResidentCompensation_codec);
		ScaleParam_.WriteTo(p1, _repeated_ScaleParam_codec);
		if (MapIndex != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(MapIndex);
		}
		if (LeaderFormationPos != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(LeaderFormationPos);
		}
		if (TDJourneyNameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(TDJourneyNameStrKey);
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
		if (LevelType != GDTribulationLevelType.GDTribulationLevelType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LevelType);
		}
		if (PreLevelID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreLevelID);
		}
		if (StartWeeks != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartWeeks);
		}
		if (MapDummyName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapDummyName);
		}
		num += ResidentCompensation_.CalculateSize(_repeated_ResidentCompensation_codec);
		num += ScaleParam_.CalculateSize(_repeated_ScaleParam_codec);
		if (MapIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapIndex);
		}
		if (LeaderFormationPos != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeaderFormationPos);
		}
		if (TDJourneyNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TDJourneyNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LevelType != GDTribulationLevelType.GDTribulationLevelType_Unknow)
		{
			LevelType = p1.LevelType;
		}
		if (p1.PreLevelID != 0)
		{
			PreLevelID = p1.PreLevelID;
		}
		if (p1.StartWeeks != 0)
		{
			StartWeeks = p1.StartWeeks;
		}
		if (p1.MapDummyName.Length != 0)
		{
			MapDummyName = p1.MapDummyName;
		}
		if (ResidentCompensation_ == CommonFields.DefaultInts)
		{
			ResidentCompensation_ = CommonFields.TempInts;
			ResidentCompensation_.Add(p1.ResidentCompensation_);
			if (ResidentCompensation_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ResidentCompensation_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ResidentCompensation_.Add(p1.ResidentCompensation_);
		}
		if (ScaleParam_ == CommonFields.DefaultInts)
		{
			ScaleParam_ = CommonFields.TempInts;
			ScaleParam_.Add(p1.ScaleParam_);
			if (ScaleParam_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ScaleParam_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ScaleParam_.Add(p1.ScaleParam_);
		}
		if (p1.MapIndex != 0)
		{
			MapIndex = p1.MapIndex;
		}
		if (p1.LeaderFormationPos != 0)
		{
			LeaderFormationPos = p1.LeaderFormationPos;
		}
		if (p1.TDJourneyNameStrKey.Length != 0)
		{
			TDJourneyNameStrKey = p1.TDJourneyNameStrKey;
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
				LevelType_ = (GDTribulationLevelType)p1.ReadEnum();
				break;
			case 32u:
				PreLevelID = p1.ReadInt32();
				break;
			case 40u:
				StartWeeks = p1.ReadInt32();
				break;
			case 50u:
				MapDummyName = string.Intern(p1.ReadString());
				break;
			case 56u:
			case 58u:
				if (ResidentCompensation_ == CommonFields.DefaultInts)
				{
					ResidentCompensation_ = CommonFields.TempInts;
					ResidentCompensation_.AddEntriesFrom(p1, _repeated_ResidentCompensation_codec);
					if (ResidentCompensation_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ResidentCompensation_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ResidentCompensation_.AddEntriesFrom(p1, _repeated_ResidentCompensation_codec);
				}
				break;
			case 64u:
			case 66u:
				if (ScaleParam_ == CommonFields.DefaultInts)
				{
					ScaleParam_ = CommonFields.TempInts;
					ScaleParam_.AddEntriesFrom(p1, _repeated_ScaleParam_codec);
					if (ScaleParam_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ScaleParam_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ScaleParam_.AddEntriesFrom(p1, _repeated_ScaleParam_codec);
				}
				break;
			case 72u:
				MapIndex = p1.ReadInt32();
				break;
			case 80u:
				LeaderFormationPos = p1.ReadInt32();
				break;
			case 90u:
				TDJourneyNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
