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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectSeasonInfo(ConfigDataSelfBuildSectSeasonInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PlayOffSeasonNum_ = p1.PlayOffSeasonNum_;
		SeasonStartTime_ = p1.SeasonStartTime_;
		SeasonRewardTime_ = p1.SeasonRewardTime_;
		SeasonRewardEndTime_ = p1.SeasonRewardEndTime_;
		SeasonFinishTime_ = p1.SeasonFinishTime_;
		EmbattleDropId_ = p1.EmbattleDropId_;
		EmbattleCity_ = p1.EmbattleCity_.Clone();
		OrganIds_ = p1.OrganIds_.Clone();
		MapPath_ = p1.MapPath_;
		WeeklyMissionIds_ = p1.WeeklyMissionIds_.Clone();
		SeasonMissionIds_ = p1.SeasonMissionIds_.Clone();
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectSeasonInfo Clone()
	{
		return new ConfigDataSelfBuildSectSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectSeasonInfo p1)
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
		if (PlayOffSeasonNum != p1.PlayOffSeasonNum)
		{
			return false;
		}
		if (SeasonStartTime != p1.SeasonStartTime)
		{
			return false;
		}
		if (SeasonRewardTime != p1.SeasonRewardTime)
		{
			return false;
		}
		if (SeasonRewardEndTime != p1.SeasonRewardEndTime)
		{
			return false;
		}
		if (SeasonFinishTime != p1.SeasonFinishTime)
		{
			return false;
		}
		if (EmbattleDropId != p1.EmbattleDropId)
		{
			return false;
		}
		if (!EmbattleCity_.Equals(p1.EmbattleCity_))
		{
			return false;
		}
		if (!OrganIds_.Equals(p1.OrganIds_))
		{
			return false;
		}
		if (MapPath != p1.MapPath)
		{
			return false;
		}
		if (!WeeklyMissionIds_.Equals(p1.WeeklyMissionIds_))
		{
			return false;
		}
		if (!SeasonMissionIds_.Equals(p1.SeasonMissionIds_))
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (PlayOffSeasonNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PlayOffSeasonNum);
		}
		if (SeasonStartTime.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(SeasonStartTime);
		}
		if (SeasonRewardTime.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(SeasonRewardTime);
		}
		if (SeasonRewardEndTime.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(SeasonRewardEndTime);
		}
		if (SeasonFinishTime.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(SeasonFinishTime);
		}
		if (EmbattleDropId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(EmbattleDropId);
		}
		EmbattleCity_.WriteTo(p1, _repeated_EmbattleCity_codec);
		OrganIds_.WriteTo(p1, _repeated_OrganIds_codec);
		if (MapPath.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(MapPath);
		}
		WeeklyMissionIds_.WriteTo(p1, _repeated_WeeklyMissionIds_codec);
		SeasonMissionIds_.WriteTo(p1, _repeated_SeasonMissionIds_codec);
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataSelfBuildSectSeasonInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PlayOffSeasonNum != 0)
		{
			PlayOffSeasonNum = p1.PlayOffSeasonNum;
		}
		if (p1.SeasonStartTime.Length != 0)
		{
			SeasonStartTime = p1.SeasonStartTime;
		}
		if (p1.SeasonRewardTime.Length != 0)
		{
			SeasonRewardTime = p1.SeasonRewardTime;
		}
		if (p1.SeasonRewardEndTime.Length != 0)
		{
			SeasonRewardEndTime = p1.SeasonRewardEndTime;
		}
		if (p1.SeasonFinishTime.Length != 0)
		{
			SeasonFinishTime = p1.SeasonFinishTime;
		}
		if (p1.EmbattleDropId != 0)
		{
			EmbattleDropId = p1.EmbattleDropId;
		}
		if (EmbattleCity_ == CommonFields.DefaultInts)
		{
			EmbattleCity_ = CommonFields.TempInts;
			EmbattleCity_.Add(p1.EmbattleCity_);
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
			EmbattleCity_.Add(p1.EmbattleCity_);
		}
		if (OrganIds_ == CommonFields.DefaultInts)
		{
			OrganIds_ = CommonFields.TempInts;
			OrganIds_.Add(p1.OrganIds_);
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
			OrganIds_.Add(p1.OrganIds_);
		}
		if (p1.MapPath.Length != 0)
		{
			MapPath = p1.MapPath;
		}
		if (WeeklyMissionIds_ == CommonFields.DefaultInts)
		{
			WeeklyMissionIds_ = CommonFields.TempInts;
			WeeklyMissionIds_.Add(p1.WeeklyMissionIds_);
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
			WeeklyMissionIds_.Add(p1.WeeklyMissionIds_);
		}
		if (SeasonMissionIds_ == CommonFields.DefaultInts)
		{
			SeasonMissionIds_ = CommonFields.TempInts;
			SeasonMissionIds_.Add(p1.SeasonMissionIds_);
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
			SeasonMissionIds_.Add(p1.SeasonMissionIds_);
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				PlayOffSeasonNum = p1.ReadInt32();
				break;
			case 34u:
				SeasonStartTime = string.Intern(p1.ReadString());
				break;
			case 42u:
				SeasonRewardTime = string.Intern(p1.ReadString());
				break;
			case 50u:
				SeasonRewardEndTime = string.Intern(p1.ReadString());
				break;
			case 58u:
				SeasonFinishTime = string.Intern(p1.ReadString());
				break;
			case 64u:
				EmbattleDropId = p1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (EmbattleCity_ == CommonFields.DefaultInts)
				{
					EmbattleCity_ = CommonFields.TempInts;
					EmbattleCity_.AddEntriesFrom(p1, _repeated_EmbattleCity_codec);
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
					EmbattleCity_.AddEntriesFrom(p1, _repeated_EmbattleCity_codec);
				}
				break;
			case 80u:
			case 82u:
				if (OrganIds_ == CommonFields.DefaultInts)
				{
					OrganIds_ = CommonFields.TempInts;
					OrganIds_.AddEntriesFrom(p1, _repeated_OrganIds_codec);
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
					OrganIds_.AddEntriesFrom(p1, _repeated_OrganIds_codec);
				}
				break;
			case 90u:
				MapPath = string.Intern(p1.ReadString());
				break;
			case 96u:
			case 98u:
				if (WeeklyMissionIds_ == CommonFields.DefaultInts)
				{
					WeeklyMissionIds_ = CommonFields.TempInts;
					WeeklyMissionIds_.AddEntriesFrom(p1, _repeated_WeeklyMissionIds_codec);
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
					WeeklyMissionIds_.AddEntriesFrom(p1, _repeated_WeeklyMissionIds_codec);
				}
				break;
			case 104u:
			case 106u:
				if (SeasonMissionIds_ == CommonFields.DefaultInts)
				{
					SeasonMissionIds_ = CommonFields.TempInts;
					SeasonMissionIds_.AddEntriesFrom(p1, _repeated_SeasonMissionIds_codec);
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
					SeasonMissionIds_.AddEntriesFrom(p1, _repeated_SeasonMissionIds_codec);
				}
				break;
			case 114u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
