using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouGameInfo : IMessage<ConfigDataXiyouGameInfo>, IMessage, IEquatable<ConfigDataXiyouGameInfo>, IDeepCloneable<ConfigDataXiyouGameInfo>
{
	private static readonly MessageParser<ConfigDataXiyouGameInfo> _parser = new MessageParser<ConfigDataXiyouGameInfo>(() => new ConfigDataXiyouGameInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InitMonsterRefinerIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_InitMonsterRefinerIdList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> InitMonsterRefinerIdList_ = CommonFields.DefaultInts;

	public const int AllMonsterRefinerIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AllMonsterRefinerIdList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> AllMonsterRefinerIdList_ = CommonFields.DefaultInts;

	public const int InitRelicIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_InitRelicIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> InitRelicIdList_ = CommonFields.DefaultInts;

	public const int AllRelicIdListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AllRelicIdList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> AllRelicIdList_ = CommonFields.DefaultInts;

	public const int WayPointLevelCountFieldNumber = 7;

	private int WayPointLevelCount_;

	public const int CanBuyPackIdListFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_CanBuyPackIdList_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> CanBuyPackIdList_ = CommonFields.DefaultInts;

	public const int DifficultyEffectInfoListFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_DifficultyEffectInfoList_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> DifficultyEffectInfoList_ = CommonFields.DefaultInts;

	public const int MissionListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_MissionList_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> MissionList_ = CommonFields.DefaultInts;

	public const int CompleteFacultyPointFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_CompleteFacultyPoint_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> CompleteFacultyPoint_ = CommonFields.DefaultInts;

	public const int CutInVideoIDFieldNumber = 12;

	private int CutInVideoID_;

	public const int CanCustomizeCardCountFieldNumber = 13;

	private int CanCustomizeCardCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouGameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouGameInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> InitMonsterRefinerIdList => InitMonsterRefinerIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AllMonsterRefinerIdList => AllMonsterRefinerIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InitRelicIdList => InitRelicIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AllRelicIdList => AllRelicIdList_;

	[DebuggerNonUserCode]
	public int WayPointLevelCount
	{
		get
		{
			return WayPointLevelCount_;
		}
		set
		{
			WayPointLevelCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CanBuyPackIdList => CanBuyPackIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DifficultyEffectInfoList => DifficultyEffectInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionList => MissionList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompleteFacultyPoint => CompleteFacultyPoint_;

	[DebuggerNonUserCode]
	public int CutInVideoID
	{
		get
		{
			return CutInVideoID_;
		}
		set
		{
			CutInVideoID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CanCustomizeCardCount
	{
		get
		{
			return CanCustomizeCardCount_;
		}
		set
		{
			CanCustomizeCardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouGameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouGameInfo(ConfigDataXiyouGameInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		InitMonsterRefinerIdList_ = p1.InitMonsterRefinerIdList_.Clone();
		AllMonsterRefinerIdList_ = p1.AllMonsterRefinerIdList_.Clone();
		InitRelicIdList_ = p1.InitRelicIdList_.Clone();
		AllRelicIdList_ = p1.AllRelicIdList_.Clone();
		WayPointLevelCount_ = p1.WayPointLevelCount_;
		CanBuyPackIdList_ = p1.CanBuyPackIdList_.Clone();
		DifficultyEffectInfoList_ = p1.DifficultyEffectInfoList_.Clone();
		MissionList_ = p1.MissionList_.Clone();
		CompleteFacultyPoint_ = p1.CompleteFacultyPoint_.Clone();
		CutInVideoID_ = p1.CutInVideoID_;
		CanCustomizeCardCount_ = p1.CanCustomizeCardCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouGameInfo Clone()
	{
		return new ConfigDataXiyouGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouGameInfo p1)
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
		if (!InitMonsterRefinerIdList_.Equals(p1.InitMonsterRefinerIdList_))
		{
			return false;
		}
		if (!AllMonsterRefinerIdList_.Equals(p1.AllMonsterRefinerIdList_))
		{
			return false;
		}
		if (!InitRelicIdList_.Equals(p1.InitRelicIdList_))
		{
			return false;
		}
		if (!AllRelicIdList_.Equals(p1.AllRelicIdList_))
		{
			return false;
		}
		if (WayPointLevelCount != p1.WayPointLevelCount)
		{
			return false;
		}
		if (!CanBuyPackIdList_.Equals(p1.CanBuyPackIdList_))
		{
			return false;
		}
		if (!DifficultyEffectInfoList_.Equals(p1.DifficultyEffectInfoList_))
		{
			return false;
		}
		if (!MissionList_.Equals(p1.MissionList_))
		{
			return false;
		}
		if (!CompleteFacultyPoint_.Equals(p1.CompleteFacultyPoint_))
		{
			return false;
		}
		if (CutInVideoID != p1.CutInVideoID)
		{
			return false;
		}
		if (CanCustomizeCardCount != p1.CanCustomizeCardCount)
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
		num ^= InitMonsterRefinerIdList_.GetHashCode();
		num ^= AllMonsterRefinerIdList_.GetHashCode();
		num ^= InitRelicIdList_.GetHashCode();
		num ^= AllRelicIdList_.GetHashCode();
		if (WayPointLevelCount != 0)
		{
			num ^= WayPointLevelCount.GetHashCode();
		}
		num ^= CanBuyPackIdList_.GetHashCode();
		num ^= DifficultyEffectInfoList_.GetHashCode();
		num ^= MissionList_.GetHashCode();
		num ^= CompleteFacultyPoint_.GetHashCode();
		if (CutInVideoID != 0)
		{
			num ^= CutInVideoID.GetHashCode();
		}
		if (CanCustomizeCardCount != 0)
		{
			num ^= CanCustomizeCardCount.GetHashCode();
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
		InitMonsterRefinerIdList_.WriteTo(p1, _repeated_InitMonsterRefinerIdList_codec);
		AllMonsterRefinerIdList_.WriteTo(p1, _repeated_AllMonsterRefinerIdList_codec);
		InitRelicIdList_.WriteTo(p1, _repeated_InitRelicIdList_codec);
		AllRelicIdList_.WriteTo(p1, _repeated_AllRelicIdList_codec);
		if (WayPointLevelCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(WayPointLevelCount);
		}
		CanBuyPackIdList_.WriteTo(p1, _repeated_CanBuyPackIdList_codec);
		DifficultyEffectInfoList_.WriteTo(p1, _repeated_DifficultyEffectInfoList_codec);
		MissionList_.WriteTo(p1, _repeated_MissionList_codec);
		CompleteFacultyPoint_.WriteTo(p1, _repeated_CompleteFacultyPoint_codec);
		if (CutInVideoID != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(CutInVideoID);
		}
		if (CanCustomizeCardCount != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(CanCustomizeCardCount);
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
		num += InitMonsterRefinerIdList_.CalculateSize(_repeated_InitMonsterRefinerIdList_codec);
		num += AllMonsterRefinerIdList_.CalculateSize(_repeated_AllMonsterRefinerIdList_codec);
		num += InitRelicIdList_.CalculateSize(_repeated_InitRelicIdList_codec);
		num += AllRelicIdList_.CalculateSize(_repeated_AllRelicIdList_codec);
		if (WayPointLevelCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WayPointLevelCount);
		}
		num += CanBuyPackIdList_.CalculateSize(_repeated_CanBuyPackIdList_codec);
		num += DifficultyEffectInfoList_.CalculateSize(_repeated_DifficultyEffectInfoList_codec);
		num += MissionList_.CalculateSize(_repeated_MissionList_codec);
		num += CompleteFacultyPoint_.CalculateSize(_repeated_CompleteFacultyPoint_codec);
		if (CutInVideoID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CutInVideoID);
		}
		if (CanCustomizeCardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanCustomizeCardCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouGameInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (InitMonsterRefinerIdList_ == CommonFields.DefaultInts)
		{
			InitMonsterRefinerIdList_ = CommonFields.TempInts;
			InitMonsterRefinerIdList_.Add(p1.InitMonsterRefinerIdList_);
			if (InitMonsterRefinerIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InitMonsterRefinerIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InitMonsterRefinerIdList_.Add(p1.InitMonsterRefinerIdList_);
		}
		if (AllMonsterRefinerIdList_ == CommonFields.DefaultInts)
		{
			AllMonsterRefinerIdList_ = CommonFields.TempInts;
			AllMonsterRefinerIdList_.Add(p1.AllMonsterRefinerIdList_);
			if (AllMonsterRefinerIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AllMonsterRefinerIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AllMonsterRefinerIdList_.Add(p1.AllMonsterRefinerIdList_);
		}
		if (InitRelicIdList_ == CommonFields.DefaultInts)
		{
			InitRelicIdList_ = CommonFields.TempInts;
			InitRelicIdList_.Add(p1.InitRelicIdList_);
			if (InitRelicIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InitRelicIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InitRelicIdList_.Add(p1.InitRelicIdList_);
		}
		if (AllRelicIdList_ == CommonFields.DefaultInts)
		{
			AllRelicIdList_ = CommonFields.TempInts;
			AllRelicIdList_.Add(p1.AllRelicIdList_);
			if (AllRelicIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AllRelicIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AllRelicIdList_.Add(p1.AllRelicIdList_);
		}
		if (p1.WayPointLevelCount != 0)
		{
			WayPointLevelCount = p1.WayPointLevelCount;
		}
		if (CanBuyPackIdList_ == CommonFields.DefaultInts)
		{
			CanBuyPackIdList_ = CommonFields.TempInts;
			CanBuyPackIdList_.Add(p1.CanBuyPackIdList_);
			if (CanBuyPackIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CanBuyPackIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CanBuyPackIdList_.Add(p1.CanBuyPackIdList_);
		}
		if (DifficultyEffectInfoList_ == CommonFields.DefaultInts)
		{
			DifficultyEffectInfoList_ = CommonFields.TempInts;
			DifficultyEffectInfoList_.Add(p1.DifficultyEffectInfoList_);
			if (DifficultyEffectInfoList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DifficultyEffectInfoList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DifficultyEffectInfoList_.Add(p1.DifficultyEffectInfoList_);
		}
		if (MissionList_ == CommonFields.DefaultInts)
		{
			MissionList_ = CommonFields.TempInts;
			MissionList_.Add(p1.MissionList_);
			if (MissionList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionList_.Add(p1.MissionList_);
		}
		if (CompleteFacultyPoint_ == CommonFields.DefaultInts)
		{
			CompleteFacultyPoint_ = CommonFields.TempInts;
			CompleteFacultyPoint_.Add(p1.CompleteFacultyPoint_);
			if (CompleteFacultyPoint_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CompleteFacultyPoint_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CompleteFacultyPoint_.Add(p1.CompleteFacultyPoint_);
		}
		if (p1.CutInVideoID != 0)
		{
			CutInVideoID = p1.CutInVideoID;
		}
		if (p1.CanCustomizeCardCount != 0)
		{
			CanCustomizeCardCount = p1.CanCustomizeCardCount;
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
			case 26u:
				if (InitMonsterRefinerIdList_ == CommonFields.DefaultInts)
				{
					InitMonsterRefinerIdList_ = CommonFields.TempInts;
					InitMonsterRefinerIdList_.AddEntriesFrom(p1, _repeated_InitMonsterRefinerIdList_codec);
					if (InitMonsterRefinerIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InitMonsterRefinerIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InitMonsterRefinerIdList_.AddEntriesFrom(p1, _repeated_InitMonsterRefinerIdList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (AllMonsterRefinerIdList_ == CommonFields.DefaultInts)
				{
					AllMonsterRefinerIdList_ = CommonFields.TempInts;
					AllMonsterRefinerIdList_.AddEntriesFrom(p1, _repeated_AllMonsterRefinerIdList_codec);
					if (AllMonsterRefinerIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AllMonsterRefinerIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AllMonsterRefinerIdList_.AddEntriesFrom(p1, _repeated_AllMonsterRefinerIdList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (InitRelicIdList_ == CommonFields.DefaultInts)
				{
					InitRelicIdList_ = CommonFields.TempInts;
					InitRelicIdList_.AddEntriesFrom(p1, _repeated_InitRelicIdList_codec);
					if (InitRelicIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InitRelicIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InitRelicIdList_.AddEntriesFrom(p1, _repeated_InitRelicIdList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (AllRelicIdList_ == CommonFields.DefaultInts)
				{
					AllRelicIdList_ = CommonFields.TempInts;
					AllRelicIdList_.AddEntriesFrom(p1, _repeated_AllRelicIdList_codec);
					if (AllRelicIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AllRelicIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AllRelicIdList_.AddEntriesFrom(p1, _repeated_AllRelicIdList_codec);
				}
				break;
			case 56u:
				WayPointLevelCount = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (CanBuyPackIdList_ == CommonFields.DefaultInts)
				{
					CanBuyPackIdList_ = CommonFields.TempInts;
					CanBuyPackIdList_.AddEntriesFrom(p1, _repeated_CanBuyPackIdList_codec);
					if (CanBuyPackIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CanBuyPackIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CanBuyPackIdList_.AddEntriesFrom(p1, _repeated_CanBuyPackIdList_codec);
				}
				break;
			case 72u:
			case 74u:
				if (DifficultyEffectInfoList_ == CommonFields.DefaultInts)
				{
					DifficultyEffectInfoList_ = CommonFields.TempInts;
					DifficultyEffectInfoList_.AddEntriesFrom(p1, _repeated_DifficultyEffectInfoList_codec);
					if (DifficultyEffectInfoList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DifficultyEffectInfoList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DifficultyEffectInfoList_.AddEntriesFrom(p1, _repeated_DifficultyEffectInfoList_codec);
				}
				break;
			case 80u:
			case 82u:
				if (MissionList_ == CommonFields.DefaultInts)
				{
					MissionList_ = CommonFields.TempInts;
					MissionList_.AddEntriesFrom(p1, _repeated_MissionList_codec);
					if (MissionList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionList_.AddEntriesFrom(p1, _repeated_MissionList_codec);
				}
				break;
			case 88u:
			case 90u:
				if (CompleteFacultyPoint_ == CommonFields.DefaultInts)
				{
					CompleteFacultyPoint_ = CommonFields.TempInts;
					CompleteFacultyPoint_.AddEntriesFrom(p1, _repeated_CompleteFacultyPoint_codec);
					if (CompleteFacultyPoint_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CompleteFacultyPoint_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CompleteFacultyPoint_.AddEntriesFrom(p1, _repeated_CompleteFacultyPoint_codec);
				}
				break;
			case 96u:
				CutInVideoID = p1.ReadInt32();
				break;
			case 104u:
				CanCustomizeCardCount = p1.ReadInt32();
				break;
			}
		}
	}
}
