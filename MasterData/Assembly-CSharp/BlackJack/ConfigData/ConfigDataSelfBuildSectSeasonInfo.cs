using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectSeasonInfo : IMessage<ConfigDataSelfBuildSectSeasonInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectSeasonInfo>, IDeepCloneable<ConfigDataSelfBuildSectSeasonInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectSeasonInfo> _parser = new MessageParser<ConfigDataSelfBuildSectSeasonInfo>(() => new ConfigDataSelfBuildSectSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PlayOffSeasonNumFieldNumber = 3;

	private int PlayOffSeasonNum_;

	public const int SeasonStartTimeFieldNumber = 4;

	private string SeasonStartTime_ = "";

	public const int SeasonRewardTimeFieldNumber = 5;

	private string SeasonRewardTime_ = "";

	public const int SeasonRewardEndTimeFieldNumber = 6;

	private string SeasonRewardEndTime_ = "";

	public const int SeasonFinishTimeFieldNumber = 7;

	private string SeasonFinishTime_ = "";

	public const int EmbattleDropIdFieldNumber = 8;

	private int EmbattleDropId_;

	public const int EmbattleCityFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_EmbattleCity_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> EmbattleCity_ = CommonFields.DefaultInts;

	public const int OrganIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_OrganIds_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> OrganIds_ = CommonFields.DefaultInts;

	public const int MapPathFieldNumber = 11;

	private string MapPath_ = "";

	public const int WeeklyMissionIdsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_WeeklyMissionIds_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> WeeklyMissionIds_ = CommonFields.DefaultInts;

	public const int SeasonMissionIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_SeasonMissionIds_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> SeasonMissionIds_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 14;

	private string DescStrKey_ = "";

	public DateTime StartDate { get; set; }

	public DateTime SeasonRewardProtectDate { get; set; }

	public DateTime RewardStartDate { get; set; }

	public DateTime RewardEndDate { get; set; }

	public DateTime FinishDate { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectSeasonInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PlayOffSeasonNum
	{
		get
		{
			return PlayOffSeasonNum_;
		}
		set
		{
			PlayOffSeasonNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SeasonStartTime
	{
		get
		{
			return SeasonStartTime_;
		}
		set
		{
			SeasonStartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SeasonRewardTime
	{
		get
		{
			return SeasonRewardTime_;
		}
		set
		{
			SeasonRewardTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SeasonRewardEndTime
	{
		get
		{
			return SeasonRewardEndTime_;
		}
		set
		{
			SeasonRewardEndTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SeasonFinishTime
	{
		get
		{
			return SeasonFinishTime_;
		}
		set
		{
			SeasonFinishTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EmbattleDropId
	{
		get
		{
			return EmbattleDropId_;
		}
		set
		{
			EmbattleDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EmbattleCity => EmbattleCity_;

	[DebuggerNonUserCode]
	public RepeatedField<int> OrganIds => OrganIds_;

	[DebuggerNonUserCode]
	public string MapPath
	{
		get
		{
			return MapPath_;
		}
		set
		{
			MapPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> WeeklyMissionIds => WeeklyMissionIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SeasonMissionIds => SeasonMissionIds_;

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
	public ConfigDataSelfBuildSectSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectSeasonInfo(ConfigDataSelfBuildSectSeasonInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PlayOffSeasonNum_ = _1.PlayOffSeasonNum_;
		SeasonStartTime_ = _1.SeasonStartTime_;
		SeasonRewardTime_ = _1.SeasonRewardTime_;
		SeasonRewardEndTime_ = _1.SeasonRewardEndTime_;
		SeasonFinishTime_ = _1.SeasonFinishTime_;
		EmbattleDropId_ = _1.EmbattleDropId_;
		EmbattleCity_ = _1.EmbattleCity_.Clone();
		OrganIds_ = _1.OrganIds_.Clone();
		MapPath_ = _1.MapPath_;
		WeeklyMissionIds_ = _1.WeeklyMissionIds_.Clone();
		SeasonMissionIds_ = _1.SeasonMissionIds_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectSeasonInfo Clone()
	{
		return new ConfigDataSelfBuildSectSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectSeasonInfo _1)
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
		if (PlayOffSeasonNum != _1.PlayOffSeasonNum)
		{
			return false;
		}
		if (SeasonStartTime != _1.SeasonStartTime)
		{
			return false;
		}
		if (SeasonRewardTime != _1.SeasonRewardTime)
		{
			return false;
		}
		if (SeasonRewardEndTime != _1.SeasonRewardEndTime)
		{
			return false;
		}
		if (SeasonFinishTime != _1.SeasonFinishTime)
		{
			return false;
		}
		if (EmbattleDropId != _1.EmbattleDropId)
		{
			return false;
		}
		if (!EmbattleCity_.Equals(_1.EmbattleCity_))
		{
			return false;
		}
		if (!OrganIds_.Equals(_1.OrganIds_))
		{
			return false;
		}
		if (MapPath != _1.MapPath)
		{
			return false;
		}
		if (!WeeklyMissionIds_.Equals(_1.WeeklyMissionIds_))
		{
			return false;
		}
		if (!SeasonMissionIds_.Equals(_1.SeasonMissionIds_))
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
		if (PlayOffSeasonNum != 0)
		{
			num ^= PlayOffSeasonNum.GetHashCode();
		}
		if (SeasonStartTime.Length != 0)
		{
			num ^= SeasonStartTime.GetHashCode();
		}
		if (SeasonRewardTime.Length != 0)
		{
			num ^= SeasonRewardTime.GetHashCode();
		}
		if (SeasonRewardEndTime.Length != 0)
		{
			num ^= SeasonRewardEndTime.GetHashCode();
		}
		if (SeasonFinishTime.Length != 0)
		{
			num ^= SeasonFinishTime.GetHashCode();
		}
		if (EmbattleDropId != 0)
		{
			num ^= EmbattleDropId.GetHashCode();
		}
		num ^= EmbattleCity_.GetHashCode();
		num ^= OrganIds_.GetHashCode();
		if (MapPath.Length != 0)
		{
			num ^= MapPath.GetHashCode();
		}
		num ^= WeeklyMissionIds_.GetHashCode();
		num ^= SeasonMissionIds_.GetHashCode();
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
		if (PlayOffSeasonNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PlayOffSeasonNum);
		}
		if (SeasonStartTime.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(SeasonStartTime);
		}
		if (SeasonRewardTime.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(SeasonRewardTime);
		}
		if (SeasonRewardEndTime.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(SeasonRewardEndTime);
		}
		if (SeasonFinishTime.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(SeasonFinishTime);
		}
		if (EmbattleDropId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(EmbattleDropId);
		}
		EmbattleCity_.WriteTo(_1, _repeated_EmbattleCity_codec);
		OrganIds_.WriteTo(_1, _repeated_OrganIds_codec);
		if (MapPath.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(MapPath);
		}
		WeeklyMissionIds_.WriteTo(_1, _repeated_WeeklyMissionIds_codec);
		SeasonMissionIds_.WriteTo(_1, _repeated_SeasonMissionIds_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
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
		if (PlayOffSeasonNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayOffSeasonNum);
		}
		if (SeasonStartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SeasonStartTime);
		}
		if (SeasonRewardTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SeasonRewardTime);
		}
		if (SeasonRewardEndTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SeasonRewardEndTime);
		}
		if (SeasonFinishTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SeasonFinishTime);
		}
		if (EmbattleDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EmbattleDropId);
		}
		num += EmbattleCity_.CalculateSize(_repeated_EmbattleCity_codec);
		num += OrganIds_.CalculateSize(_repeated_OrganIds_codec);
		if (MapPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapPath);
		}
		num += WeeklyMissionIds_.CalculateSize(_repeated_WeeklyMissionIds_codec);
		num += SeasonMissionIds_.CalculateSize(_repeated_SeasonMissionIds_codec);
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
	public void MergeFrom(ConfigDataSelfBuildSectSeasonInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.PlayOffSeasonNum != 0)
		{
			PlayOffSeasonNum = _1.PlayOffSeasonNum;
		}
		if (_1.SeasonStartTime.Length != 0)
		{
			SeasonStartTime = _1.SeasonStartTime;
		}
		if (_1.SeasonRewardTime.Length != 0)
		{
			SeasonRewardTime = _1.SeasonRewardTime;
		}
		if (_1.SeasonRewardEndTime.Length != 0)
		{
			SeasonRewardEndTime = _1.SeasonRewardEndTime;
		}
		if (_1.SeasonFinishTime.Length != 0)
		{
			SeasonFinishTime = _1.SeasonFinishTime;
		}
		if (_1.EmbattleDropId != 0)
		{
			EmbattleDropId = _1.EmbattleDropId;
		}
		if (EmbattleCity_ == CommonFields.DefaultInts)
		{
			EmbattleCity_ = CommonFields.TempInts;
			EmbattleCity_.Add(_1.EmbattleCity_);
			if (EmbattleCity_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EmbattleCity_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EmbattleCity_.Add(_1.EmbattleCity_);
		}
		if (OrganIds_ == CommonFields.DefaultInts)
		{
			OrganIds_ = CommonFields.TempInts;
			OrganIds_.Add(_1.OrganIds_);
			if (OrganIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OrganIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OrganIds_.Add(_1.OrganIds_);
		}
		if (_1.MapPath.Length != 0)
		{
			MapPath = _1.MapPath;
		}
		if (WeeklyMissionIds_ == CommonFields.DefaultInts)
		{
			WeeklyMissionIds_ = CommonFields.TempInts;
			WeeklyMissionIds_.Add(_1.WeeklyMissionIds_);
			if (WeeklyMissionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				WeeklyMissionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			WeeklyMissionIds_.Add(_1.WeeklyMissionIds_);
		}
		if (SeasonMissionIds_ == CommonFields.DefaultInts)
		{
			SeasonMissionIds_ = CommonFields.TempInts;
			SeasonMissionIds_.Add(_1.SeasonMissionIds_);
			if (SeasonMissionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SeasonMissionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SeasonMissionIds_.Add(_1.SeasonMissionIds_);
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
				PlayOffSeasonNum = _1.ReadInt32();
				break;
			case 34u:
				SeasonStartTime = string.Intern(_1.ReadString());
				break;
			case 42u:
				SeasonRewardTime = string.Intern(_1.ReadString());
				break;
			case 50u:
				SeasonRewardEndTime = string.Intern(_1.ReadString());
				break;
			case 58u:
				SeasonFinishTime = string.Intern(_1.ReadString());
				break;
			case 64u:
				EmbattleDropId = _1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (EmbattleCity_ == CommonFields.DefaultInts)
				{
					EmbattleCity_ = CommonFields.TempInts;
					EmbattleCity_.AddEntriesFrom(_1, _repeated_EmbattleCity_codec);
					if (EmbattleCity_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EmbattleCity_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EmbattleCity_.AddEntriesFrom(_1, _repeated_EmbattleCity_codec);
				}
				break;
			case 80u:
			case 82u:
				if (OrganIds_ == CommonFields.DefaultInts)
				{
					OrganIds_ = CommonFields.TempInts;
					OrganIds_.AddEntriesFrom(_1, _repeated_OrganIds_codec);
					if (OrganIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OrganIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OrganIds_.AddEntriesFrom(_1, _repeated_OrganIds_codec);
				}
				break;
			case 90u:
				MapPath = string.Intern(_1.ReadString());
				break;
			case 96u:
			case 98u:
				if (WeeklyMissionIds_ == CommonFields.DefaultInts)
				{
					WeeklyMissionIds_ = CommonFields.TempInts;
					WeeklyMissionIds_.AddEntriesFrom(_1, _repeated_WeeklyMissionIds_codec);
					if (WeeklyMissionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						WeeklyMissionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					WeeklyMissionIds_.AddEntriesFrom(_1, _repeated_WeeklyMissionIds_codec);
				}
				break;
			case 104u:
			case 106u:
				if (SeasonMissionIds_ == CommonFields.DefaultInts)
				{
					SeasonMissionIds_ = CommonFields.TempInts;
					SeasonMissionIds_.AddEntriesFrom(_1, _repeated_SeasonMissionIds_codec);
					if (SeasonMissionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SeasonMissionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SeasonMissionIds_.AddEntriesFrom(_1, _repeated_SeasonMissionIds_codec);
				}
				break;
			case 114u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
