using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWuDaoCupSectInfo : IMessage<ConfigDataWuDaoCupSectInfo>, IMessage, IEquatable<ConfigDataWuDaoCupSectInfo>, IDeepCloneable<ConfigDataWuDaoCupSectInfo>
{
	private Dictionary<long, ConfigDataWuDaoCupLevelInfo> m_levelsByKey;

	private static readonly MessageParser<ConfigDataWuDaoCupSectInfo> _parser = new MessageParser<ConfigDataWuDaoCupSectInfo>(() => new ConfigDataWuDaoCupSectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BannedCareersFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BannedCareers_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> BannedCareers_ = CommonFields.DefaultInts;

	public const int CareerActorMaxFieldNumber = 4;

	private int CareerActorMax_;

	public const int IsChallengeFieldNumber = 5;

	private bool IsChallenge_;

	public const int PreSectIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_PreSectIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> PreSectIds_ = CommonFields.DefaultInts;

	public const int ChampionBuffIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ChampionBuffIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> ChampionBuffIds_ = CommonFields.DefaultInts;

	public const int IconFieldNumber = 8;

	private string Icon_ = "";

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 10;

	private string DescStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWuDaoCupSectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWuDaoCupSectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> BannedCareers => BannedCareers_;

	[DebuggerNonUserCode]
	public int CareerActorMax
	{
		get
		{
			return CareerActorMax_;
		}
		set
		{
			CareerActorMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsChallenge
	{
		get
		{
			return IsChallenge_;
		}
		set
		{
			IsChallenge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PreSectIds => PreSectIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ChampionBuffIds => ChampionBuffIds_;

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string BannedDesc => ConfigDataUtils._0024Shb(DescStrKey);

	public void AddLevelInfo(ConfigDataWuDaoCupLevelInfo p1)
	{
		if (m_levelsByKey == null)
		{
			m_levelsByKey = new Dictionary<long, ConfigDataWuDaoCupLevelInfo>();
		}
		long key = MakeLevelKey(p1.Difficulty, p1.Prosperity);
		m_levelsByKey.set_Item(key, p1);
	}

	public ConfigDataWuDaoCupLevelInfo GetLevelInfo(int p1, int p2)
	{
		if (m_levelsByKey == null)
		{
			return null;
		}
		m_levelsByKey.TryGetValue(MakeLevelKey(p1, p2), out var value);
		return value;
	}

	public IEnumerable<ConfigDataWuDaoCupLevelInfo> GetAllLevels()
	{
		if (m_levelsByKey == null)
		{
			yield break;
		}
		foreach (ConfigDataWuDaoCupLevelInfo value in m_levelsByKey.Values)
		{
			yield return value;
		}
	}

	private static long MakeLevelKey(int p1, int p2)
	{
		return (long)p1 * 100000L + p2;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupSectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupSectInfo(ConfigDataWuDaoCupSectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BannedCareers_ = p1.BannedCareers_.Clone();
		CareerActorMax_ = p1.CareerActorMax_;
		IsChallenge_ = p1.IsChallenge_;
		PreSectIds_ = p1.PreSectIds_.Clone();
		ChampionBuffIds_ = p1.ChampionBuffIds_.Clone();
		Icon_ = p1.Icon_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupSectInfo Clone()
	{
		return new ConfigDataWuDaoCupSectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWuDaoCupSectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWuDaoCupSectInfo p1)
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
		if (!BannedCareers_.Equals(p1.BannedCareers_))
		{
			return false;
		}
		if (CareerActorMax != p1.CareerActorMax)
		{
			return false;
		}
		if (IsChallenge != p1.IsChallenge)
		{
			return false;
		}
		if (!PreSectIds_.Equals(p1.PreSectIds_))
		{
			return false;
		}
		if (!ChampionBuffIds_.Equals(p1.ChampionBuffIds_))
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		num ^= BannedCareers_.GetHashCode();
		if (CareerActorMax != 0)
		{
			num ^= CareerActorMax.GetHashCode();
		}
		if (IsChallenge)
		{
			num ^= IsChallenge.GetHashCode();
		}
		num ^= PreSectIds_.GetHashCode();
		num ^= ChampionBuffIds_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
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
		BannedCareers_.WriteTo(p1, _repeated_BannedCareers_codec);
		if (CareerActorMax != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CareerActorMax);
		}
		if (IsChallenge)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsChallenge);
		}
		PreSectIds_.WriteTo(p1, _repeated_PreSectIds_codec);
		ChampionBuffIds_.WriteTo(p1, _repeated_ChampionBuffIds_codec);
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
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
		num += BannedCareers_.CalculateSize(_repeated_BannedCareers_codec);
		if (CareerActorMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CareerActorMax);
		}
		if (IsChallenge)
		{
			num += 2;
		}
		num += PreSectIds_.CalculateSize(_repeated_PreSectIds_codec);
		num += ChampionBuffIds_.CalculateSize(_repeated_ChampionBuffIds_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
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
	public void MergeFrom(ConfigDataWuDaoCupSectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BannedCareers_ == CommonFields.DefaultInts)
		{
			BannedCareers_ = CommonFields.TempInts;
			BannedCareers_.Add(p1.BannedCareers_);
			if (BannedCareers_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BannedCareers_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BannedCareers_.Add(p1.BannedCareers_);
		}
		if (p1.CareerActorMax != 0)
		{
			CareerActorMax = p1.CareerActorMax;
		}
		if (p1.IsChallenge)
		{
			IsChallenge = p1.IsChallenge;
		}
		if (PreSectIds_ == CommonFields.DefaultInts)
		{
			PreSectIds_ = CommonFields.TempInts;
			PreSectIds_.Add(p1.PreSectIds_);
			if (PreSectIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PreSectIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PreSectIds_.Add(p1.PreSectIds_);
		}
		if (ChampionBuffIds_ == CommonFields.DefaultInts)
		{
			ChampionBuffIds_ = CommonFields.TempInts;
			ChampionBuffIds_.Add(p1.ChampionBuffIds_);
			if (ChampionBuffIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ChampionBuffIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ChampionBuffIds_.Add(p1.ChampionBuffIds_);
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
			case 26u:
				if (BannedCareers_ == CommonFields.DefaultInts)
				{
					BannedCareers_ = CommonFields.TempInts;
					BannedCareers_.AddEntriesFrom(p1, _repeated_BannedCareers_codec);
					if (BannedCareers_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BannedCareers_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BannedCareers_.AddEntriesFrom(p1, _repeated_BannedCareers_codec);
				}
				break;
			case 32u:
				CareerActorMax = p1.ReadInt32();
				break;
			case 40u:
				IsChallenge = p1.ReadBool();
				break;
			case 48u:
			case 50u:
				if (PreSectIds_ == CommonFields.DefaultInts)
				{
					PreSectIds_ = CommonFields.TempInts;
					PreSectIds_.AddEntriesFrom(p1, _repeated_PreSectIds_codec);
					if (PreSectIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PreSectIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PreSectIds_.AddEntriesFrom(p1, _repeated_PreSectIds_codec);
				}
				break;
			case 56u:
			case 58u:
				if (ChampionBuffIds_ == CommonFields.DefaultInts)
				{
					ChampionBuffIds_ = CommonFields.TempInts;
					ChampionBuffIds_.AddEntriesFrom(p1, _repeated_ChampionBuffIds_codec);
					if (ChampionBuffIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ChampionBuffIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ChampionBuffIds_.AddEntriesFrom(p1, _repeated_ChampionBuffIds_codec);
				}
				break;
			case 66u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
