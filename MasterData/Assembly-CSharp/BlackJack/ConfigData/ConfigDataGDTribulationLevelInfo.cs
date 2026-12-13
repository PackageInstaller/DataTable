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

	public string TDJourneyName => ConfigDataUtils._0024MGb(TDJourneyNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLevelInfo(ConfigDataGDTribulationLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelType_ = _1.LevelType_;
		PreLevelID_ = _1.PreLevelID_;
		StartWeeks_ = _1.StartWeeks_;
		MapDummyName_ = _1.MapDummyName_;
		ResidentCompensation_ = _1.ResidentCompensation_.Clone();
		ScaleParam_ = _1.ScaleParam_.Clone();
		MapIndex_ = _1.MapIndex_;
		LeaderFormationPos_ = _1.LeaderFormationPos_;
		TDJourneyNameStrKey_ = _1.TDJourneyNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLevelInfo Clone()
	{
		return new ConfigDataGDTribulationLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGDTribulationLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationLevelInfo _1)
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
		if (LevelType != _1.LevelType)
		{
			return false;
		}
		if (PreLevelID != _1.PreLevelID)
		{
			return false;
		}
		if (StartWeeks != _1.StartWeeks)
		{
			return false;
		}
		if (MapDummyName != _1.MapDummyName)
		{
			return false;
		}
		if (!ResidentCompensation_.Equals(_1.ResidentCompensation_))
		{
			return false;
		}
		if (!ScaleParam_.Equals(_1.ScaleParam_))
		{
			return false;
		}
		if (MapIndex != _1.MapIndex)
		{
			return false;
		}
		if (LeaderFormationPos != _1.LeaderFormationPos)
		{
			return false;
		}
		if (TDJourneyNameStrKey != _1.TDJourneyNameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LevelType != GDTribulationLevelType.GDTribulationLevelType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)LevelType);
		}
		if (PreLevelID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PreLevelID);
		}
		if (StartWeeks != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StartWeeks);
		}
		if (MapDummyName.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(MapDummyName);
		}
		ResidentCompensation_.WriteTo(_1, _repeated_ResidentCompensation_codec);
		ScaleParam_.WriteTo(_1, _repeated_ScaleParam_codec);
		if (MapIndex != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(MapIndex);
		}
		if (LeaderFormationPos != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(LeaderFormationPos);
		}
		if (TDJourneyNameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(TDJourneyNameStrKey);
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
	public void MergeFrom(ConfigDataGDTribulationLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LevelType != GDTribulationLevelType.GDTribulationLevelType_Unknow)
		{
			LevelType = _1.LevelType;
		}
		if (_1.PreLevelID != 0)
		{
			PreLevelID = _1.PreLevelID;
		}
		if (_1.StartWeeks != 0)
		{
			StartWeeks = _1.StartWeeks;
		}
		if (_1.MapDummyName.Length != 0)
		{
			MapDummyName = _1.MapDummyName;
		}
		if (ResidentCompensation_ == CommonFields.DefaultInts)
		{
			ResidentCompensation_ = CommonFields.TempInts;
			ResidentCompensation_.Add(_1.ResidentCompensation_);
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
			ResidentCompensation_.Add(_1.ResidentCompensation_);
		}
		if (ScaleParam_ == CommonFields.DefaultInts)
		{
			ScaleParam_ = CommonFields.TempInts;
			ScaleParam_.Add(_1.ScaleParam_);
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
			ScaleParam_.Add(_1.ScaleParam_);
		}
		if (_1.MapIndex != 0)
		{
			MapIndex = _1.MapIndex;
		}
		if (_1.LeaderFormationPos != 0)
		{
			LeaderFormationPos = _1.LeaderFormationPos;
		}
		if (_1.TDJourneyNameStrKey.Length != 0)
		{
			TDJourneyNameStrKey = _1.TDJourneyNameStrKey;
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
				LevelType_ = (GDTribulationLevelType)_1.ReadEnum();
				break;
			case 32u:
				PreLevelID = _1.ReadInt32();
				break;
			case 40u:
				StartWeeks = _1.ReadInt32();
				break;
			case 50u:
				MapDummyName = string.Intern(_1.ReadString());
				break;
			case 56u:
			case 58u:
				if (ResidentCompensation_ == CommonFields.DefaultInts)
				{
					ResidentCompensation_ = CommonFields.TempInts;
					ResidentCompensation_.AddEntriesFrom(_1, _repeated_ResidentCompensation_codec);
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
					ResidentCompensation_.AddEntriesFrom(_1, _repeated_ResidentCompensation_codec);
				}
				break;
			case 64u:
			case 66u:
				if (ScaleParam_ == CommonFields.DefaultInts)
				{
					ScaleParam_ = CommonFields.TempInts;
					ScaleParam_.AddEntriesFrom(_1, _repeated_ScaleParam_codec);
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
					ScaleParam_.AddEntriesFrom(_1, _repeated_ScaleParam_codec);
				}
				break;
			case 72u:
				MapIndex = _1.ReadInt32();
				break;
			case 80u:
				LeaderFormationPos = _1.ReadInt32();
				break;
			case 90u:
				TDJourneyNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
