using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRefineDemonOrderDispatchInfo : IMessage<ConfigDataRefineDemonOrderDispatchInfo>, IMessage, IEquatable<ConfigDataRefineDemonOrderDispatchInfo>, IDeepCloneable<ConfigDataRefineDemonOrderDispatchInfo>
{
	private static readonly MessageParser<ConfigDataRefineDemonOrderDispatchInfo> _parser = new MessageParser<ConfigDataRefineDemonOrderDispatchInfo>(() => new ConfigDataRefineDemonOrderDispatchInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockScoreFieldNumber = 3;

	private int UnlockScore_;

	public const int InitOrderCountFieldNumber = 4;

	private int InitOrderCount_;

	public const int RefreshTimeFieldNumber = 5;

	private int RefreshTime_;

	public const int RandonWeightFieldNumber = 6;

	private static readonly FieldCodec<WeightItem> _repeated_RandonWeight_codec = FieldCodec.ForMessage(50u, WeightItem.Parser);

	private RepeatedField<WeightItem> RandonWeight_ = CommonFields.DefaultWeightItems;

	public const int MaxOrderFieldNumber = 7;

	private int MaxOrder_;

	public const int BonusOrderCountFieldNumber = 8;

	private int BonusOrderCount_;

	public const int BonusOrderRateFieldNumber = 9;

	private int BonusOrderRate_;

	public const int BonusRandonWeightFieldNumber = 10;

	private static readonly FieldCodec<WeightItem> _repeated_BonusRandonWeight_codec = FieldCodec.ForMessage(82u, WeightItem.Parser);

	private RepeatedField<WeightItem> BonusRandonWeight_ = CommonFields.DefaultWeightItems;

	public const int BonusOrderMaxCountFieldNumber = 11;

	private int BonusOrderMaxCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRefineDemonOrderDispatchInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRefineDemonOrderDispatchInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnlockScore
	{
		get
		{
			return UnlockScore_;
		}
		set
		{
			UnlockScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitOrderCount
	{
		get
		{
			return InitOrderCount_;
		}
		set
		{
			InitOrderCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RefreshTime
	{
		get
		{
			return RefreshTime_;
		}
		set
		{
			RefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<WeightItem> RandonWeight => RandonWeight_;

	[DebuggerNonUserCode]
	public int MaxOrder
	{
		get
		{
			return MaxOrder_;
		}
		set
		{
			MaxOrder_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BonusOrderCount
	{
		get
		{
			return BonusOrderCount_;
		}
		set
		{
			BonusOrderCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BonusOrderRate
	{
		get
		{
			return BonusOrderRate_;
		}
		set
		{
			BonusOrderRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<WeightItem> BonusRandonWeight => BonusRandonWeight_;

	[DebuggerNonUserCode]
	public int BonusOrderMaxCount
	{
		get
		{
			return BonusOrderMaxCount_;
		}
		set
		{
			BonusOrderMaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderDispatchInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderDispatchInfo(ConfigDataRefineDemonOrderDispatchInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockScore_ = p1.UnlockScore_;
		InitOrderCount_ = p1.InitOrderCount_;
		RefreshTime_ = p1.RefreshTime_;
		RandonWeight_ = p1.RandonWeight_.Clone();
		MaxOrder_ = p1.MaxOrder_;
		BonusOrderCount_ = p1.BonusOrderCount_;
		BonusOrderRate_ = p1.BonusOrderRate_;
		BonusRandonWeight_ = p1.BonusRandonWeight_.Clone();
		BonusOrderMaxCount_ = p1.BonusOrderMaxCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderDispatchInfo Clone()
	{
		return new ConfigDataRefineDemonOrderDispatchInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRefineDemonOrderDispatchInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRefineDemonOrderDispatchInfo p1)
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
		if (UnlockScore != p1.UnlockScore)
		{
			return false;
		}
		if (InitOrderCount != p1.InitOrderCount)
		{
			return false;
		}
		if (RefreshTime != p1.RefreshTime)
		{
			return false;
		}
		if (!RandonWeight_.Equals(p1.RandonWeight_))
		{
			return false;
		}
		if (MaxOrder != p1.MaxOrder)
		{
			return false;
		}
		if (BonusOrderCount != p1.BonusOrderCount)
		{
			return false;
		}
		if (BonusOrderRate != p1.BonusOrderRate)
		{
			return false;
		}
		if (!BonusRandonWeight_.Equals(p1.BonusRandonWeight_))
		{
			return false;
		}
		if (BonusOrderMaxCount != p1.BonusOrderMaxCount)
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
		if (UnlockScore != 0)
		{
			num ^= UnlockScore.GetHashCode();
		}
		if (InitOrderCount != 0)
		{
			num ^= InitOrderCount.GetHashCode();
		}
		if (RefreshTime != 0)
		{
			num ^= RefreshTime.GetHashCode();
		}
		num ^= RandonWeight_.GetHashCode();
		if (MaxOrder != 0)
		{
			num ^= MaxOrder.GetHashCode();
		}
		if (BonusOrderCount != 0)
		{
			num ^= BonusOrderCount.GetHashCode();
		}
		if (BonusOrderRate != 0)
		{
			num ^= BonusOrderRate.GetHashCode();
		}
		num ^= BonusRandonWeight_.GetHashCode();
		if (BonusOrderMaxCount != 0)
		{
			num ^= BonusOrderMaxCount.GetHashCode();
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
		if (UnlockScore != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnlockScore);
		}
		if (InitOrderCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(InitOrderCount);
		}
		if (RefreshTime != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RefreshTime);
		}
		RandonWeight_.WriteTo(p1, _repeated_RandonWeight_codec);
		if (MaxOrder != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MaxOrder);
		}
		if (BonusOrderCount != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BonusOrderCount);
		}
		if (BonusOrderRate != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(BonusOrderRate);
		}
		BonusRandonWeight_.WriteTo(p1, _repeated_BonusRandonWeight_codec);
		if (BonusOrderMaxCount != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(BonusOrderMaxCount);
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
		if (UnlockScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockScore);
		}
		if (InitOrderCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitOrderCount);
		}
		if (RefreshTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshTime);
		}
		num += RandonWeight_.CalculateSize(_repeated_RandonWeight_codec);
		if (MaxOrder != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxOrder);
		}
		if (BonusOrderCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BonusOrderCount);
		}
		if (BonusOrderRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BonusOrderRate);
		}
		num += BonusRandonWeight_.CalculateSize(_repeated_BonusRandonWeight_codec);
		if (BonusOrderMaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BonusOrderMaxCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRefineDemonOrderDispatchInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.UnlockScore != 0)
		{
			UnlockScore = p1.UnlockScore;
		}
		if (p1.InitOrderCount != 0)
		{
			InitOrderCount = p1.InitOrderCount;
		}
		if (p1.RefreshTime != 0)
		{
			RefreshTime = p1.RefreshTime;
		}
		if (RandonWeight_ == CommonFields.DefaultWeightItems)
		{
			RandonWeight_ = CommonFields.TempWeightItems;
			RandonWeight_.Add(p1.RandonWeight_);
			if (RandonWeight_.Count != 0)
			{
				CommonFields.TempWeightItems = new RepeatedField<WeightItem>();
			}
			else
			{
				RandonWeight_ = CommonFields.DefaultWeightItems;
			}
		}
		else
		{
			RandonWeight_.Add(p1.RandonWeight_);
		}
		if (p1.MaxOrder != 0)
		{
			MaxOrder = p1.MaxOrder;
		}
		if (p1.BonusOrderCount != 0)
		{
			BonusOrderCount = p1.BonusOrderCount;
		}
		if (p1.BonusOrderRate != 0)
		{
			BonusOrderRate = p1.BonusOrderRate;
		}
		if (BonusRandonWeight_ == CommonFields.DefaultWeightItems)
		{
			BonusRandonWeight_ = CommonFields.TempWeightItems;
			BonusRandonWeight_.Add(p1.BonusRandonWeight_);
			if (BonusRandonWeight_.Count != 0)
			{
				CommonFields.TempWeightItems = new RepeatedField<WeightItem>();
			}
			else
			{
				BonusRandonWeight_ = CommonFields.DefaultWeightItems;
			}
		}
		else
		{
			BonusRandonWeight_.Add(p1.BonusRandonWeight_);
		}
		if (p1.BonusOrderMaxCount != 0)
		{
			BonusOrderMaxCount = p1.BonusOrderMaxCount;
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
				UnlockScore = p1.ReadInt32();
				break;
			case 32u:
				InitOrderCount = p1.ReadInt32();
				break;
			case 40u:
				RefreshTime = p1.ReadInt32();
				break;
			case 50u:
				if (RandonWeight_ == CommonFields.DefaultWeightItems)
				{
					RandonWeight_ = CommonFields.TempWeightItems;
					RandonWeight_.AddEntriesFrom(p1, _repeated_RandonWeight_codec);
					if (RandonWeight_.Count != 0)
					{
						CommonFields.TempWeightItems = new RepeatedField<WeightItem>();
					}
					else
					{
						RandonWeight_ = CommonFields.DefaultWeightItems;
					}
				}
				else
				{
					RandonWeight_.AddEntriesFrom(p1, _repeated_RandonWeight_codec);
				}
				break;
			case 56u:
				MaxOrder = p1.ReadInt32();
				break;
			case 64u:
				BonusOrderCount = p1.ReadInt32();
				break;
			case 72u:
				BonusOrderRate = p1.ReadInt32();
				break;
			case 82u:
				if (BonusRandonWeight_ == CommonFields.DefaultWeightItems)
				{
					BonusRandonWeight_ = CommonFields.TempWeightItems;
					BonusRandonWeight_.AddEntriesFrom(p1, _repeated_BonusRandonWeight_codec);
					if (BonusRandonWeight_.Count != 0)
					{
						CommonFields.TempWeightItems = new RepeatedField<WeightItem>();
					}
					else
					{
						BonusRandonWeight_ = CommonFields.DefaultWeightItems;
					}
				}
				else
				{
					BonusRandonWeight_.AddEntriesFrom(p1, _repeated_BonusRandonWeight_codec);
				}
				break;
			case 88u:
				BonusOrderMaxCount = p1.ReadInt32();
				break;
			}
		}
	}
}
