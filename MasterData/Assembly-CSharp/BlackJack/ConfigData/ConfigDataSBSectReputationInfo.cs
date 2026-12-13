using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectReputationInfo : IMessage<ConfigDataSBSectReputationInfo>, IMessage, IEquatable<ConfigDataSBSectReputationInfo>, IDeepCloneable<ConfigDataSBSectReputationInfo>
{
	public static Dictionary<int, ConfigDataSBSectReputationSeasonInfo> ReputationSeasonId2SeasonInfoMap = new Dictionary<int, ConfigDataSBSectReputationSeasonInfo>();

	private static readonly MessageParser<ConfigDataSBSectReputationInfo> _parser = new MessageParser<ConfigDataSBSectReputationInfo>(() => new ConfigDataSBSectReputationInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SeasonIdFieldNumber = 3;

	private int SeasonId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int ExpFieldNumber = 5;

	private int Exp_;

	public const int RewardFieldNumber = 6;

	private int Reward_;

	public const int UnlockFunctionFieldNumber = 7;

	private static readonly FieldCodec<SBSReputationUnlockInfo> _repeated_UnlockFunction_codec = FieldCodec.ForMessage(58u, SBSReputationUnlockInfo.Parser);

	private RepeatedField<SBSReputationUnlockInfo> UnlockFunction_ = CommonFields.DefaultSBSReputationUnlockInfos;

	public const int QualityFieldNumber = 8;

	private string Quality_ = "";

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int LevelNameStrKeyFieldNumber = 10;

	private string LevelNameStrKey_ = "";

	public const int UnlockDescStrKeyFieldNumber = 11;

	private string UnlockDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectReputationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectReputationInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SBSReputationUnlockInfo> UnlockFunction => UnlockFunction_;

	[DebuggerNonUserCode]
	public string Quality
	{
		get
		{
			return Quality_;
		}
		set
		{
			Quality_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string LevelNameStrKey
	{
		get
		{
			return LevelNameStrKey_;
		}
		set
		{
			LevelNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LevelName => ConfigDataUtils._0024kGb(LevelNameStrKey);

	[DebuggerNonUserCode]
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024kGb(UnlockDescStrKey);

	public static ConfigDataSBSectReputationSeasonInfo GetSBSectReputationSeasonInfo(int _1)
	{
		if (!ReputationSeasonId2SeasonInfoMap.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public static int GetSBSectReputationLevelReward(int _1, int _1)
	{
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = GetSBSectReputationSeasonInfo(_1);
		if (sBSectReputationSeasonInfo == null)
		{
			return 0;
		}
		if (_1 >= sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level)
		{
			return sBSectReputationSeasonInfo.MaxLevelReputationInfo.Reward;
		}
		if (sBSectReputationSeasonInfo.ReputationLevelInfoMap.TryGetValue(_1, out var value))
		{
			return value.Reward;
		}
		return 0;
	}

	public static List<SBSReputationUnlockInfo> GetSBSectReputationUnlockInfos(int _1, int _1, int _1)
	{
		if (_1 <= _1)
		{
			return null;
		}
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = GetSBSectReputationSeasonInfo(_1);
		if (sBSectReputationSeasonInfo == null)
		{
			return null;
		}
		List<SBSReputationUnlockInfo> list = null;
		for (int i = _1 + 1; i <= _1 && (sBSectReputationSeasonInfo.MaxLevelReputationInfo == null || i < sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level); i++)
		{
			if (sBSectReputationSeasonInfo.ReputationLevelInfoMap.TryGetValue(i, out var value) && value.UnlockFunction.Count > 0)
			{
				if (list == null)
				{
					list = new List<SBSReputationUnlockInfo>();
				}
				list.AddRange(value.UnlockFunction);
			}
		}
		return list;
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectReputationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectReputationInfo(ConfigDataSBSectReputationInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SeasonId_ = _1.SeasonId_;
		Level_ = _1.Level_;
		Exp_ = _1.Exp_;
		Reward_ = _1.Reward_;
		UnlockFunction_ = _1.UnlockFunction_.Clone();
		Quality_ = _1.Quality_;
		NameStrKey_ = _1.NameStrKey_;
		LevelNameStrKey_ = _1.LevelNameStrKey_;
		UnlockDescStrKey_ = _1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectReputationInfo Clone()
	{
		return new ConfigDataSBSectReputationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectReputationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectReputationInfo _1)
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
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (!UnlockFunction_.Equals(_1.UnlockFunction_))
		{
			return false;
		}
		if (Quality != _1.Quality)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (LevelNameStrKey != _1.LevelNameStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != _1.UnlockDescStrKey)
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
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		num ^= UnlockFunction_.GetHashCode();
		if (Quality.Length != 0)
		{
			num ^= Quality.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (LevelNameStrKey.Length != 0)
		{
			num ^= LevelNameStrKey.GetHashCode();
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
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
		if (SeasonId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SeasonId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Exp);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Reward);
		}
		UnlockFunction_.WriteTo(_1, _repeated_UnlockFunction_codec);
		if (Quality.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(Quality);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
		}
		if (LevelNameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(LevelNameStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(UnlockDescStrKey);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		num += UnlockFunction_.CalculateSize(_repeated_UnlockFunction_codec);
		if (Quality.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Quality);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (LevelNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LevelNameStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectReputationInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SeasonId != 0)
		{
			SeasonId = _1.SeasonId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.Exp != 0)
		{
			Exp = _1.Exp;
		}
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		if (UnlockFunction_ == CommonFields.DefaultSBSReputationUnlockInfos)
		{
			UnlockFunction_ = CommonFields.TempSBSReputationUnlockInfos;
			UnlockFunction_.Add(_1.UnlockFunction_);
			if (UnlockFunction_.Count != 0)
			{
				CommonFields.TempSBSReputationUnlockInfos = new RepeatedField<SBSReputationUnlockInfo>();
			}
			else
			{
				UnlockFunction_ = CommonFields.DefaultSBSReputationUnlockInfos;
			}
		}
		else
		{
			UnlockFunction_.Add(_1.UnlockFunction_);
		}
		if (_1.Quality.Length != 0)
		{
			Quality = _1.Quality;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.LevelNameStrKey.Length != 0)
		{
			LevelNameStrKey = _1.LevelNameStrKey;
		}
		if (_1.UnlockDescStrKey.Length != 0)
		{
			UnlockDescStrKey = _1.UnlockDescStrKey;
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
				SeasonId = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
				Exp = _1.ReadInt32();
				break;
			case 48u:
				Reward = _1.ReadInt32();
				break;
			case 58u:
				if (UnlockFunction_ == CommonFields.DefaultSBSReputationUnlockInfos)
				{
					UnlockFunction_ = CommonFields.TempSBSReputationUnlockInfos;
					UnlockFunction_.AddEntriesFrom(_1, _repeated_UnlockFunction_codec);
					if (UnlockFunction_.Count != 0)
					{
						CommonFields.TempSBSReputationUnlockInfos = new RepeatedField<SBSReputationUnlockInfo>();
					}
					else
					{
						UnlockFunction_ = CommonFields.DefaultSBSReputationUnlockInfos;
					}
				}
				else
				{
					UnlockFunction_.AddEntriesFrom(_1, _repeated_UnlockFunction_codec);
				}
				break;
			case 66u:
				Quality = string.Intern(_1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				LevelNameStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				UnlockDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
