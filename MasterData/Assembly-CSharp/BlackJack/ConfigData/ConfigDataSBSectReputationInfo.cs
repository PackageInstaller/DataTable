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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string LevelName => ConfigDataUtils._0024Shb(LevelNameStrKey);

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

	public string UnlockDesc => ConfigDataUtils._0024Shb(UnlockDescStrKey);

	public static ConfigDataSBSectReputationSeasonInfo GetSBSectReputationSeasonInfo(int p1)
	{
		if (!ReputationSeasonId2SeasonInfoMap.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public static int GetSBSectReputationLevelReward(int p1, int p2)
	{
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = GetSBSectReputationSeasonInfo(p1);
		if (sBSectReputationSeasonInfo == null)
		{
			return 0;
		}
		if (p2 >= sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level)
		{
			return sBSectReputationSeasonInfo.MaxLevelReputationInfo.Reward;
		}
		if (sBSectReputationSeasonInfo.ReputationLevelInfoMap.TryGetValue(p2, out var value))
		{
			return value.Reward;
		}
		return 0;
	}

	public static List<SBSReputationUnlockInfo> GetSBSectReputationUnlockInfos(int p1, int p2, int p3)
	{
		if (p3 <= p2)
		{
			return null;
		}
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = GetSBSectReputationSeasonInfo(p1);
		if (sBSectReputationSeasonInfo == null)
		{
			return null;
		}
		List<SBSReputationUnlockInfo> list = null;
		for (int i = p2 + 1; i <= p3 && (sBSectReputationSeasonInfo.MaxLevelReputationInfo == null || i < sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level); i++)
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
	public ConfigDataSBSectReputationInfo(ConfigDataSBSectReputationInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SeasonId_ = p1.SeasonId_;
		Level_ = p1.Level_;
		Exp_ = p1.Exp_;
		Reward_ = p1.Reward_;
		UnlockFunction_ = p1.UnlockFunction_.Clone();
		Quality_ = p1.Quality_;
		NameStrKey_ = p1.NameStrKey_;
		LevelNameStrKey_ = p1.LevelNameStrKey_;
		UnlockDescStrKey_ = p1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectReputationInfo Clone()
	{
		return new ConfigDataSBSectReputationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectReputationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectReputationInfo p1)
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
		if (Level != p1.Level)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (!UnlockFunction_.Equals(p1.UnlockFunction_))
		{
			return false;
		}
		if (Quality != p1.Quality)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (LevelNameStrKey != p1.LevelNameStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != p1.UnlockDescStrKey)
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
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Exp);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Reward);
		}
		UnlockFunction_.WriteTo(p1, _repeated_UnlockFunction_codec);
		if (Quality.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Quality);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
		}
		if (LevelNameStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(LevelNameStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(UnlockDescStrKey);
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
	public void MergeFrom(ConfigDataSBSectReputationInfo p1)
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
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.Exp != 0)
		{
			Exp = p1.Exp;
		}
		if (p1.Reward != 0)
		{
			Reward = p1.Reward;
		}
		if (UnlockFunction_ == CommonFields.DefaultSBSReputationUnlockInfos)
		{
			UnlockFunction_ = CommonFields.TempSBSReputationUnlockInfos;
			UnlockFunction_.Add(p1.UnlockFunction_);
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
			UnlockFunction_.Add(p1.UnlockFunction_);
		}
		if (p1.Quality.Length != 0)
		{
			Quality = p1.Quality;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.LevelNameStrKey.Length != 0)
		{
			LevelNameStrKey = p1.LevelNameStrKey;
		}
		if (p1.UnlockDescStrKey.Length != 0)
		{
			UnlockDescStrKey = p1.UnlockDescStrKey;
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
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
				Exp = p1.ReadInt32();
				break;
			case 48u:
				Reward = p1.ReadInt32();
				break;
			case 58u:
				if (UnlockFunction_ == CommonFields.DefaultSBSReputationUnlockInfos)
				{
					UnlockFunction_ = CommonFields.TempSBSReputationUnlockInfos;
					UnlockFunction_.AddEntriesFrom(p1, _repeated_UnlockFunction_codec);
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
					UnlockFunction_.AddEntriesFrom(p1, _repeated_UnlockFunction_codec);
				}
				break;
			case 66u:
				Quality = string.Intern(p1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				LevelNameStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				UnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
