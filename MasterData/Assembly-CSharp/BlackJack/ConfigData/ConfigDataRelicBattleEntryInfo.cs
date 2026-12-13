using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRelicBattleEntryInfo : IMessage<ConfigDataRelicBattleEntryInfo>, IMessage, IEquatable<ConfigDataRelicBattleEntryInfo>, IDeepCloneable<ConfigDataRelicBattleEntryInfo>
{
	private Dictionary<int, List<ConfigDataRelicBattleLevelInfo>> m_diffToLevelIds = new Dictionary<int, List<ConfigDataRelicBattleLevelInfo>>();

	public List<int> AllYongCharIds = new List<int>();

	private static Dictionary<int, ConfigDataRelicBattleEntryInfo> s_activityId2EntryInfos = new Dictionary<int, ConfigDataRelicBattleEntryInfo>();

	private static readonly MessageParser<ConfigDataRelicBattleEntryInfo> _parser = new MessageParser<ConfigDataRelicBattleEntryInfo>(() => new ConfigDataRelicBattleEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIDFieldNumber = 3;

	private int ActivityID_;

	public const int DifficutiesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Difficuties_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Difficuties_ = CommonFields.DefaultInts;

	public const int RankDifficultyFieldNumber = 5;

	private int RankDifficulty_;

	public const int RelicIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RelicIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> RelicIds_ = CommonFields.DefaultInts;

	public const int LevelIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_LevelIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> LevelIds_ = CommonFields.DefaultInts;

	public const int RelicCharIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_RelicCharIds_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> RelicCharIds_ = CommonFields.DefaultInts;

	public const int YongCharIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_YongCharIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> YongCharIds_ = CommonFields.DefaultInts;

	public const int MissionIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_MissionIds_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> MissionIds_ = CommonFields.DefaultInts;

	public const int ESTypeFieldNumber = 11;

	private EquipSeparatorType ESType_;

	public const int StaticPoolIdFieldNumber = 12;

	private int StaticPoolId_;

	public const int InHistoryFieldNumber = 13;

	private bool InHistory_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRelicBattleEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRelicBattleEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityID
	{
		get
		{
			return ActivityID_;
		}
		set
		{
			ActivityID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Difficuties => Difficuties_;

	[DebuggerNonUserCode]
	public int RankDifficulty
	{
		get
		{
			return RankDifficulty_;
		}
		set
		{
			RankDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RelicIds => RelicIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelIds => LevelIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RelicCharIds => RelicCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> YongCharIds => YongCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionIds => MissionIds_;

	[DebuggerNonUserCode]
	public EquipSeparatorType ESType
	{
		get
		{
			return ESType_;
		}
		set
		{
			ESType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StaticPoolId
	{
		get
		{
			return StaticPoolId_;
		}
		set
		{
			StaticPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool InHistory
	{
		get
		{
			return InHistory_;
		}
		set
		{
			InHistory_ = value;
		}
	}

	public void RegistLevelConf(ConfigDataRelicBattleLevelInfo _1)
	{
		if (_1 != null)
		{
			if (!m_diffToLevelIds.TryGetValue(_1.Difficulty, out var value))
			{
				value = new List<ConfigDataRelicBattleLevelInfo>();
				m_diffToLevelIds.set_Item(_1.Difficulty, value);
			}
			value.Add(_1);
		}
	}

	public IEnumerable<ConfigDataRelicBattleLevelInfo> GetLevelIdsOfDiff(int _1)
	{
		if (!m_diffToLevelIds.TryGetValue(_1, out var value))
		{
			yield break;
		}
		foreach (ConfigDataRelicBattleLevelInfo item in value)
		{
			yield return item;
		}
	}

	public IEnumerable<int> GetLevelIdsOfDiff2(int _1)
	{
		IEnumerable<ConfigDataRelicBattleLevelInfo> levelIdsOfDiff = GetLevelIdsOfDiff(_1);
		foreach (ConfigDataRelicBattleLevelInfo item in levelIdsOfDiff)
		{
			yield return item.ID;
		}
	}

	public bool IsLevelExist(int _1, int _1)
	{
		if (!m_diffToLevelIds.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.FindIndex((ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo) => configDataRelicBattleLevelInfo.ID == _1) != -1;
	}

	public IEnumerable<int> GetLowDifficultyLevels(ConfigDataRelicBattleLevelInfo _1)
	{
		if (_1 == null || !m_diffToLevelIds.TryGetValue(_1.Difficulty, out var value))
		{
			yield break;
		}
		int indx = value.FindIndex((ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo) => configDataRelicBattleLevelInfo.ID == _1.ID);
		if (indx == -1)
		{
			yield break;
		}
		foreach (int difficuty in Difficuties)
		{
			if (difficuty < _1.Difficulty && m_diffToLevelIds.TryGetValue(difficuty, out var value2) && indx < value2.Count)
			{
				yield return value2.get_Item(indx).ID;
			}
		}
	}

	public int GetRelicIdOfDifficulty(int _1)
	{
		int num = 0;
		for (int i = 0; i < Difficuties.Count; i++)
		{
			if (Difficuties.get_Item(i) == _1)
			{
				num = i;
				break;
			}
		}
		if (num < RelicIds.Count)
		{
			return RelicIds.get_Item(num);
		}
		return 0;
	}

	public IEnumerable<int> GetRankLevelIds()
	{
		foreach (ConfigDataRelicBattleLevelInfo item in GetLevelIdsOfDiff(RankDifficulty))
		{
			yield return item.ID;
		}
	}

	public static void RegistEntryInfo(ConfigDataRelicBattleEntryInfo _1)
	{
		if (_1 != null)
		{
			s_activityId2EntryInfos.set_Item(_1.ActivityID, _1);
		}
	}

	public static ConfigDataRelicBattleEntryInfo GetEntryConfigByActivityId(int _1)
	{
		if (s_activityId2EntryInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataRelicBattleEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRelicBattleEntryInfo(ConfigDataRelicBattleEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityID_ = _1.ActivityID_;
		Difficuties_ = _1.Difficuties_.Clone();
		RankDifficulty_ = _1.RankDifficulty_;
		RelicIds_ = _1.RelicIds_.Clone();
		LevelIds_ = _1.LevelIds_.Clone();
		RelicCharIds_ = _1.RelicCharIds_.Clone();
		YongCharIds_ = _1.YongCharIds_.Clone();
		MissionIds_ = _1.MissionIds_.Clone();
		ESType_ = _1.ESType_;
		StaticPoolId_ = _1.StaticPoolId_;
		InHistory_ = _1.InHistory_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRelicBattleEntryInfo Clone()
	{
		return new ConfigDataRelicBattleEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRelicBattleEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRelicBattleEntryInfo _1)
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
		if (ActivityID != _1.ActivityID)
		{
			return false;
		}
		if (!Difficuties_.Equals(_1.Difficuties_))
		{
			return false;
		}
		if (RankDifficulty != _1.RankDifficulty)
		{
			return false;
		}
		if (!RelicIds_.Equals(_1.RelicIds_))
		{
			return false;
		}
		if (!LevelIds_.Equals(_1.LevelIds_))
		{
			return false;
		}
		if (!RelicCharIds_.Equals(_1.RelicCharIds_))
		{
			return false;
		}
		if (!YongCharIds_.Equals(_1.YongCharIds_))
		{
			return false;
		}
		if (!MissionIds_.Equals(_1.MissionIds_))
		{
			return false;
		}
		if (ESType != _1.ESType)
		{
			return false;
		}
		if (StaticPoolId != _1.StaticPoolId)
		{
			return false;
		}
		if (InHistory != _1.InHistory)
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
		if (ActivityID != 0)
		{
			num ^= ActivityID.GetHashCode();
		}
		num ^= Difficuties_.GetHashCode();
		if (RankDifficulty != 0)
		{
			num ^= RankDifficulty.GetHashCode();
		}
		num ^= RelicIds_.GetHashCode();
		num ^= LevelIds_.GetHashCode();
		num ^= RelicCharIds_.GetHashCode();
		num ^= YongCharIds_.GetHashCode();
		num ^= MissionIds_.GetHashCode();
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= ESType.GetHashCode();
		}
		if (StaticPoolId != 0)
		{
			num ^= StaticPoolId.GetHashCode();
		}
		if (InHistory)
		{
			num ^= InHistory.GetHashCode();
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
		if (ActivityID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityID);
		}
		Difficuties_.WriteTo(_1, _repeated_Difficuties_codec);
		if (RankDifficulty != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RankDifficulty);
		}
		RelicIds_.WriteTo(_1, _repeated_RelicIds_codec);
		LevelIds_.WriteTo(_1, _repeated_LevelIds_codec);
		RelicCharIds_.WriteTo(_1, _repeated_RelicCharIds_codec);
		YongCharIds_.WriteTo(_1, _repeated_YongCharIds_codec);
		MissionIds_.WriteTo(_1, _repeated_MissionIds_codec);
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			_1.WriteRawTag(88);
			_1.WriteEnum((int)ESType);
		}
		if (StaticPoolId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(StaticPoolId);
		}
		if (InHistory)
		{
			_1.WriteRawTag(104);
			_1.WriteBool(InHistory);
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
		if (ActivityID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityID);
		}
		num += Difficuties_.CalculateSize(_repeated_Difficuties_codec);
		if (RankDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankDifficulty);
		}
		num += RelicIds_.CalculateSize(_repeated_RelicIds_codec);
		num += LevelIds_.CalculateSize(_repeated_LevelIds_codec);
		num += RelicCharIds_.CalculateSize(_repeated_RelicCharIds_codec);
		num += YongCharIds_.CalculateSize(_repeated_YongCharIds_codec);
		num += MissionIds_.CalculateSize(_repeated_MissionIds_codec);
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ESType);
		}
		if (StaticPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StaticPoolId);
		}
		if (InHistory)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRelicBattleEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityID != 0)
		{
			ActivityID = _1.ActivityID;
		}
		if (Difficuties_ == CommonFields.DefaultInts)
		{
			Difficuties_ = CommonFields.TempInts;
			Difficuties_.Add(_1.Difficuties_);
			if (Difficuties_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Difficuties_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Difficuties_.Add(_1.Difficuties_);
		}
		if (_1.RankDifficulty != 0)
		{
			RankDifficulty = _1.RankDifficulty;
		}
		if (RelicIds_ == CommonFields.DefaultInts)
		{
			RelicIds_ = CommonFields.TempInts;
			RelicIds_.Add(_1.RelicIds_);
			if (RelicIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RelicIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RelicIds_.Add(_1.RelicIds_);
		}
		if (LevelIds_ == CommonFields.DefaultInts)
		{
			LevelIds_ = CommonFields.TempInts;
			LevelIds_.Add(_1.LevelIds_);
			if (LevelIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelIds_.Add(_1.LevelIds_);
		}
		if (RelicCharIds_ == CommonFields.DefaultInts)
		{
			RelicCharIds_ = CommonFields.TempInts;
			RelicCharIds_.Add(_1.RelicCharIds_);
			if (RelicCharIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RelicCharIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RelicCharIds_.Add(_1.RelicCharIds_);
		}
		if (YongCharIds_ == CommonFields.DefaultInts)
		{
			YongCharIds_ = CommonFields.TempInts;
			YongCharIds_.Add(_1.YongCharIds_);
			if (YongCharIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				YongCharIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			YongCharIds_.Add(_1.YongCharIds_);
		}
		if (MissionIds_ == CommonFields.DefaultInts)
		{
			MissionIds_ = CommonFields.TempInts;
			MissionIds_.Add(_1.MissionIds_);
			if (MissionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionIds_.Add(_1.MissionIds_);
		}
		if (_1.ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			ESType = _1.ESType;
		}
		if (_1.StaticPoolId != 0)
		{
			StaticPoolId = _1.StaticPoolId;
		}
		if (_1.InHistory)
		{
			InHistory = _1.InHistory;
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
				ActivityID = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (Difficuties_ == CommonFields.DefaultInts)
				{
					Difficuties_ = CommonFields.TempInts;
					Difficuties_.AddEntriesFrom(_1, _repeated_Difficuties_codec);
					if (Difficuties_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Difficuties_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Difficuties_.AddEntriesFrom(_1, _repeated_Difficuties_codec);
				}
				break;
			case 40u:
				RankDifficulty = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (RelicIds_ == CommonFields.DefaultInts)
				{
					RelicIds_ = CommonFields.TempInts;
					RelicIds_.AddEntriesFrom(_1, _repeated_RelicIds_codec);
					if (RelicIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RelicIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RelicIds_.AddEntriesFrom(_1, _repeated_RelicIds_codec);
				}
				break;
			case 56u:
			case 58u:
				if (LevelIds_ == CommonFields.DefaultInts)
				{
					LevelIds_ = CommonFields.TempInts;
					LevelIds_.AddEntriesFrom(_1, _repeated_LevelIds_codec);
					if (LevelIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelIds_.AddEntriesFrom(_1, _repeated_LevelIds_codec);
				}
				break;
			case 64u:
			case 66u:
				if (RelicCharIds_ == CommonFields.DefaultInts)
				{
					RelicCharIds_ = CommonFields.TempInts;
					RelicCharIds_.AddEntriesFrom(_1, _repeated_RelicCharIds_codec);
					if (RelicCharIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RelicCharIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RelicCharIds_.AddEntriesFrom(_1, _repeated_RelicCharIds_codec);
				}
				break;
			case 72u:
			case 74u:
				if (YongCharIds_ == CommonFields.DefaultInts)
				{
					YongCharIds_ = CommonFields.TempInts;
					YongCharIds_.AddEntriesFrom(_1, _repeated_YongCharIds_codec);
					if (YongCharIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						YongCharIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					YongCharIds_.AddEntriesFrom(_1, _repeated_YongCharIds_codec);
				}
				break;
			case 80u:
			case 82u:
				if (MissionIds_ == CommonFields.DefaultInts)
				{
					MissionIds_ = CommonFields.TempInts;
					MissionIds_.AddEntriesFrom(_1, _repeated_MissionIds_codec);
					if (MissionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionIds_.AddEntriesFrom(_1, _repeated_MissionIds_codec);
				}
				break;
			case 88u:
				ESType_ = (EquipSeparatorType)_1.ReadEnum();
				break;
			case 96u:
				StaticPoolId = _1.ReadInt32();
				break;
			case 104u:
				InHistory = _1.ReadBool();
				break;
			}
		}
	}
}
