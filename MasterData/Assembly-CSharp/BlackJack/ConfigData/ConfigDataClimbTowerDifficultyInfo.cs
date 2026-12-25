using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerDifficultyInfo : IMessage<ConfigDataClimbTowerDifficultyInfo>, IMessage, IEquatable<ConfigDataClimbTowerDifficultyInfo>, IDeepCloneable<ConfigDataClimbTowerDifficultyInfo>
{
	public static bool AllHasInit = false;

	public Dictionary<int, int> m_treasureCardDropEvent2ProduceCount = new Dictionary<int, int>();

	public Dictionary<int, int> m_treasureCardStoreEvent2Count = new Dictionary<int, int>();

	public Dictionary<int, int> m_treasureCardStoreEvent2Price = new Dictionary<int, int>();

	public Dictionary<int, List<int>> m_battleLevel2Triggers = new Dictionary<int, List<int>>();

	private static readonly MessageParser<ConfigDataClimbTowerDifficultyInfo> _parser = new MessageParser<ConfigDataClimbTowerDifficultyInfo>(() => new ConfigDataClimbTowerDifficultyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockDifficultyFieldNumber = 3;

	private int UnlockDifficulty_;

	public const int TreasureCardDropProduceCountFieldNumber = 4;

	private static readonly FieldCodec<ClimbTowerAdjustTreasureCardCount> _repeated_TreasureCardDropProduceCount_codec = FieldCodec.ForMessage(34u, ClimbTowerAdjustTreasureCardCount.Parser);

	private RepeatedField<ClimbTowerAdjustTreasureCardCount> TreasureCardDropProduceCount_ = CommonFields.DefaultClimbTowerAdjustTreasureCardCounts;

	public const int TreasureCardStoreCountFieldNumber = 5;

	private static readonly FieldCodec<ClimbTowerAdjustTreasureCardCount> _repeated_TreasureCardStoreCount_codec = FieldCodec.ForMessage(42u, ClimbTowerAdjustTreasureCardCount.Parser);

	private RepeatedField<ClimbTowerAdjustTreasureCardCount> TreasureCardStoreCount_ = CommonFields.DefaultClimbTowerAdjustTreasureCardCounts;

	public const int TreasureCardStorePriceFieldNumber = 6;

	private static readonly FieldCodec<ClimbTowerAdjustTreasureCardStorePrice> _repeated_TreasureCardStorePrice_codec = FieldCodec.ForMessage(50u, ClimbTowerAdjustTreasureCardStorePrice.Parser);

	private RepeatedField<ClimbTowerAdjustTreasureCardStorePrice> TreasureCardStorePrice_ = CommonFields.DefaultClimbTowerAdjustTreasureCardStorePrices;

	public const int TowerTriggerInfosFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_TowerTriggerInfos_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> TowerTriggerInfos_ = CommonFields.DefaultInts;

	public const int CurrencyAdditionFieldNumber = 8;

	private int CurrencyAddition_;

	public const int TalentPointAdditionFieldNumber = 9;

	private int TalentPointAddition_;

	public const int OpenLimitatorFieldNumber = 10;

	private bool OpenLimitator_;

	public const int DescriptionStrKeyFieldNumber = 11;

	private string DescriptionStrKey_ = "";

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerDifficultyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerDifficultyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnlockDifficulty
	{
		get
		{
			return UnlockDifficulty_;
		}
		set
		{
			UnlockDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ClimbTowerAdjustTreasureCardCount> TreasureCardDropProduceCount => TreasureCardDropProduceCount_;

	[DebuggerNonUserCode]
	public RepeatedField<ClimbTowerAdjustTreasureCardCount> TreasureCardStoreCount => TreasureCardStoreCount_;

	[DebuggerNonUserCode]
	public RepeatedField<ClimbTowerAdjustTreasureCardStorePrice> TreasureCardStorePrice => TreasureCardStorePrice_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TowerTriggerInfos => TowerTriggerInfos_;

	[DebuggerNonUserCode]
	public int CurrencyAddition
	{
		get
		{
			return CurrencyAddition_;
		}
		set
		{
			CurrencyAddition_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TalentPointAddition
	{
		get
		{
			return TalentPointAddition_;
		}
		set
		{
			TalentPointAddition_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OpenLimitator
	{
		get
		{
			return OpenLimitator_;
		}
		set
		{
			OpenLimitator_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerDifficultyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerDifficultyInfo(ConfigDataClimbTowerDifficultyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockDifficulty_ = p1.UnlockDifficulty_;
		TreasureCardDropProduceCount_ = p1.TreasureCardDropProduceCount_.Clone();
		TreasureCardStoreCount_ = p1.TreasureCardStoreCount_.Clone();
		TreasureCardStorePrice_ = p1.TreasureCardStorePrice_.Clone();
		TowerTriggerInfos_ = p1.TowerTriggerInfos_.Clone();
		CurrencyAddition_ = p1.CurrencyAddition_;
		TalentPointAddition_ = p1.TalentPointAddition_;
		OpenLimitator_ = p1.OpenLimitator_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerDifficultyInfo Clone()
	{
		return new ConfigDataClimbTowerDifficultyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataClimbTowerDifficultyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerDifficultyInfo p1)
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
		if (UnlockDifficulty != p1.UnlockDifficulty)
		{
			return false;
		}
		if (!TreasureCardDropProduceCount_.Equals(p1.TreasureCardDropProduceCount_))
		{
			return false;
		}
		if (!TreasureCardStoreCount_.Equals(p1.TreasureCardStoreCount_))
		{
			return false;
		}
		if (!TreasureCardStorePrice_.Equals(p1.TreasureCardStorePrice_))
		{
			return false;
		}
		if (!TowerTriggerInfos_.Equals(p1.TowerTriggerInfos_))
		{
			return false;
		}
		if (CurrencyAddition != p1.CurrencyAddition)
		{
			return false;
		}
		if (TalentPointAddition != p1.TalentPointAddition)
		{
			return false;
		}
		if (OpenLimitator != p1.OpenLimitator)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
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
		if (UnlockDifficulty != 0)
		{
			num ^= UnlockDifficulty.GetHashCode();
		}
		num ^= TreasureCardDropProduceCount_.GetHashCode();
		num ^= TreasureCardStoreCount_.GetHashCode();
		num ^= TreasureCardStorePrice_.GetHashCode();
		num ^= TowerTriggerInfos_.GetHashCode();
		if (CurrencyAddition != 0)
		{
			num ^= CurrencyAddition.GetHashCode();
		}
		if (TalentPointAddition != 0)
		{
			num ^= TalentPointAddition.GetHashCode();
		}
		if (OpenLimitator)
		{
			num ^= OpenLimitator.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (UnlockDifficulty != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnlockDifficulty);
		}
		TreasureCardDropProduceCount_.WriteTo(p1, _repeated_TreasureCardDropProduceCount_codec);
		TreasureCardStoreCount_.WriteTo(p1, _repeated_TreasureCardStoreCount_codec);
		TreasureCardStorePrice_.WriteTo(p1, _repeated_TreasureCardStorePrice_codec);
		TowerTriggerInfos_.WriteTo(p1, _repeated_TowerTriggerInfos_codec);
		if (CurrencyAddition != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CurrencyAddition);
		}
		if (TalentPointAddition != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(TalentPointAddition);
		}
		if (OpenLimitator)
		{
			p1.WriteRawTag(80);
			p1.WriteBool(OpenLimitator);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(DescriptionStrKey);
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
		if (UnlockDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockDifficulty);
		}
		num += TreasureCardDropProduceCount_.CalculateSize(_repeated_TreasureCardDropProduceCount_codec);
		num += TreasureCardStoreCount_.CalculateSize(_repeated_TreasureCardStoreCount_codec);
		num += TreasureCardStorePrice_.CalculateSize(_repeated_TreasureCardStorePrice_codec);
		num += TowerTriggerInfos_.CalculateSize(_repeated_TowerTriggerInfos_codec);
		if (CurrencyAddition != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrencyAddition);
		}
		if (TalentPointAddition != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalentPointAddition);
		}
		if (OpenLimitator)
		{
			num += 2;
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerDifficultyInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.UnlockDifficulty != 0)
		{
			UnlockDifficulty = p1.UnlockDifficulty;
		}
		if (TreasureCardDropProduceCount_ == CommonFields.DefaultClimbTowerAdjustTreasureCardCounts)
		{
			TreasureCardDropProduceCount_ = CommonFields.TempClimbTowerAdjustTreasureCardCounts;
			TreasureCardDropProduceCount_.Add(p1.TreasureCardDropProduceCount_);
			if (TreasureCardDropProduceCount_.Count != 0)
			{
				CommonFields.TempClimbTowerAdjustTreasureCardCounts = new RepeatedField<ClimbTowerAdjustTreasureCardCount>();
			}
			else
			{
				TreasureCardDropProduceCount_ = CommonFields.DefaultClimbTowerAdjustTreasureCardCounts;
			}
		}
		else
		{
			TreasureCardDropProduceCount_.Add(p1.TreasureCardDropProduceCount_);
		}
		if (TreasureCardStoreCount_ == CommonFields.DefaultClimbTowerAdjustTreasureCardCounts)
		{
			TreasureCardStoreCount_ = CommonFields.TempClimbTowerAdjustTreasureCardCounts;
			TreasureCardStoreCount_.Add(p1.TreasureCardStoreCount_);
			if (TreasureCardStoreCount_.Count != 0)
			{
				CommonFields.TempClimbTowerAdjustTreasureCardCounts = new RepeatedField<ClimbTowerAdjustTreasureCardCount>();
			}
			else
			{
				TreasureCardStoreCount_ = CommonFields.DefaultClimbTowerAdjustTreasureCardCounts;
			}
		}
		else
		{
			TreasureCardStoreCount_.Add(p1.TreasureCardStoreCount_);
		}
		if (TreasureCardStorePrice_ == CommonFields.DefaultClimbTowerAdjustTreasureCardStorePrices)
		{
			TreasureCardStorePrice_ = CommonFields.TempClimbTowerAdjustTreasureCardStorePrices;
			TreasureCardStorePrice_.Add(p1.TreasureCardStorePrice_);
			if (TreasureCardStorePrice_.Count != 0)
			{
				CommonFields.TempClimbTowerAdjustTreasureCardStorePrices = new RepeatedField<ClimbTowerAdjustTreasureCardStorePrice>();
			}
			else
			{
				TreasureCardStorePrice_ = CommonFields.DefaultClimbTowerAdjustTreasureCardStorePrices;
			}
		}
		else
		{
			TreasureCardStorePrice_.Add(p1.TreasureCardStorePrice_);
		}
		if (TowerTriggerInfos_ == CommonFields.DefaultInts)
		{
			TowerTriggerInfos_ = CommonFields.TempInts;
			TowerTriggerInfos_.Add(p1.TowerTriggerInfos_);
			if (TowerTriggerInfos_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TowerTriggerInfos_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TowerTriggerInfos_.Add(p1.TowerTriggerInfos_);
		}
		if (p1.CurrencyAddition != 0)
		{
			CurrencyAddition = p1.CurrencyAddition;
		}
		if (p1.TalentPointAddition != 0)
		{
			TalentPointAddition = p1.TalentPointAddition;
		}
		if (p1.OpenLimitator)
		{
			OpenLimitator = p1.OpenLimitator;
		}
		if (p1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = p1.DescriptionStrKey;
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
				UnlockDifficulty = p1.ReadInt32();
				break;
			case 34u:
				if (TreasureCardDropProduceCount_ == CommonFields.DefaultClimbTowerAdjustTreasureCardCounts)
				{
					TreasureCardDropProduceCount_ = CommonFields.TempClimbTowerAdjustTreasureCardCounts;
					TreasureCardDropProduceCount_.AddEntriesFrom(p1, _repeated_TreasureCardDropProduceCount_codec);
					if (TreasureCardDropProduceCount_.Count != 0)
					{
						CommonFields.TempClimbTowerAdjustTreasureCardCounts = new RepeatedField<ClimbTowerAdjustTreasureCardCount>();
					}
					else
					{
						TreasureCardDropProduceCount_ = CommonFields.DefaultClimbTowerAdjustTreasureCardCounts;
					}
				}
				else
				{
					TreasureCardDropProduceCount_.AddEntriesFrom(p1, _repeated_TreasureCardDropProduceCount_codec);
				}
				break;
			case 42u:
				if (TreasureCardStoreCount_ == CommonFields.DefaultClimbTowerAdjustTreasureCardCounts)
				{
					TreasureCardStoreCount_ = CommonFields.TempClimbTowerAdjustTreasureCardCounts;
					TreasureCardStoreCount_.AddEntriesFrom(p1, _repeated_TreasureCardStoreCount_codec);
					if (TreasureCardStoreCount_.Count != 0)
					{
						CommonFields.TempClimbTowerAdjustTreasureCardCounts = new RepeatedField<ClimbTowerAdjustTreasureCardCount>();
					}
					else
					{
						TreasureCardStoreCount_ = CommonFields.DefaultClimbTowerAdjustTreasureCardCounts;
					}
				}
				else
				{
					TreasureCardStoreCount_.AddEntriesFrom(p1, _repeated_TreasureCardStoreCount_codec);
				}
				break;
			case 50u:
				if (TreasureCardStorePrice_ == CommonFields.DefaultClimbTowerAdjustTreasureCardStorePrices)
				{
					TreasureCardStorePrice_ = CommonFields.TempClimbTowerAdjustTreasureCardStorePrices;
					TreasureCardStorePrice_.AddEntriesFrom(p1, _repeated_TreasureCardStorePrice_codec);
					if (TreasureCardStorePrice_.Count != 0)
					{
						CommonFields.TempClimbTowerAdjustTreasureCardStorePrices = new RepeatedField<ClimbTowerAdjustTreasureCardStorePrice>();
					}
					else
					{
						TreasureCardStorePrice_ = CommonFields.DefaultClimbTowerAdjustTreasureCardStorePrices;
					}
				}
				else
				{
					TreasureCardStorePrice_.AddEntriesFrom(p1, _repeated_TreasureCardStorePrice_codec);
				}
				break;
			case 56u:
			case 58u:
				if (TowerTriggerInfos_ == CommonFields.DefaultInts)
				{
					TowerTriggerInfos_ = CommonFields.TempInts;
					TowerTriggerInfos_.AddEntriesFrom(p1, _repeated_TowerTriggerInfos_codec);
					if (TowerTriggerInfos_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TowerTriggerInfos_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TowerTriggerInfos_.AddEntriesFrom(p1, _repeated_TowerTriggerInfos_codec);
				}
				break;
			case 64u:
				CurrencyAddition = p1.ReadInt32();
				break;
			case 72u:
				TalentPointAddition = p1.ReadInt32();
				break;
			case 80u:
				OpenLimitator = p1.ReadBool();
				break;
			case 90u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
