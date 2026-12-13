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
	public ConfigDataRefineDemonOrderDispatchInfo(ConfigDataRefineDemonOrderDispatchInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockScore_ = _1.UnlockScore_;
		InitOrderCount_ = _1.InitOrderCount_;
		RefreshTime_ = _1.RefreshTime_;
		RandonWeight_ = _1.RandonWeight_.Clone();
		MaxOrder_ = _1.MaxOrder_;
		BonusOrderCount_ = _1.BonusOrderCount_;
		BonusOrderRate_ = _1.BonusOrderRate_;
		BonusRandonWeight_ = _1.BonusRandonWeight_.Clone();
		BonusOrderMaxCount_ = _1.BonusOrderMaxCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderDispatchInfo Clone()
	{
		return new ConfigDataRefineDemonOrderDispatchInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRefineDemonOrderDispatchInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRefineDemonOrderDispatchInfo _1)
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
		if (UnlockScore != _1.UnlockScore)
		{
			return false;
		}
		if (InitOrderCount != _1.InitOrderCount)
		{
			return false;
		}
		if (RefreshTime != _1.RefreshTime)
		{
			return false;
		}
		if (!RandonWeight_.Equals(_1.RandonWeight_))
		{
			return false;
		}
		if (MaxOrder != _1.MaxOrder)
		{
			return false;
		}
		if (BonusOrderCount != _1.BonusOrderCount)
		{
			return false;
		}
		if (BonusOrderRate != _1.BonusOrderRate)
		{
			return false;
		}
		if (!BonusRandonWeight_.Equals(_1.BonusRandonWeight_))
		{
			return false;
		}
		if (BonusOrderMaxCount != _1.BonusOrderMaxCount)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (UnlockScore != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(UnlockScore);
		}
		if (InitOrderCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(InitOrderCount);
		}
		if (RefreshTime != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RefreshTime);
		}
		RandonWeight_.WriteTo(_1, _repeated_RandonWeight_codec);
		if (MaxOrder != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(MaxOrder);
		}
		if (BonusOrderCount != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BonusOrderCount);
		}
		if (BonusOrderRate != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(BonusOrderRate);
		}
		BonusRandonWeight_.WriteTo(_1, _repeated_BonusRandonWeight_codec);
		if (BonusOrderMaxCount != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(BonusOrderMaxCount);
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
	public void MergeFrom(ConfigDataRefineDemonOrderDispatchInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.UnlockScore != 0)
		{
			UnlockScore = _1.UnlockScore;
		}
		if (_1.InitOrderCount != 0)
		{
			InitOrderCount = _1.InitOrderCount;
		}
		if (_1.RefreshTime != 0)
		{
			RefreshTime = _1.RefreshTime;
		}
		if (RandonWeight_ == CommonFields.DefaultWeightItems)
		{
			RandonWeight_ = CommonFields.TempWeightItems;
			RandonWeight_.Add(_1.RandonWeight_);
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
			RandonWeight_.Add(_1.RandonWeight_);
		}
		if (_1.MaxOrder != 0)
		{
			MaxOrder = _1.MaxOrder;
		}
		if (_1.BonusOrderCount != 0)
		{
			BonusOrderCount = _1.BonusOrderCount;
		}
		if (_1.BonusOrderRate != 0)
		{
			BonusOrderRate = _1.BonusOrderRate;
		}
		if (BonusRandonWeight_ == CommonFields.DefaultWeightItems)
		{
			BonusRandonWeight_ = CommonFields.TempWeightItems;
			BonusRandonWeight_.Add(_1.BonusRandonWeight_);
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
			BonusRandonWeight_.Add(_1.BonusRandonWeight_);
		}
		if (_1.BonusOrderMaxCount != 0)
		{
			BonusOrderMaxCount = _1.BonusOrderMaxCount;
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
				UnlockScore = _1.ReadInt32();
				break;
			case 32u:
				InitOrderCount = _1.ReadInt32();
				break;
			case 40u:
				RefreshTime = _1.ReadInt32();
				break;
			case 50u:
				if (RandonWeight_ == CommonFields.DefaultWeightItems)
				{
					RandonWeight_ = CommonFields.TempWeightItems;
					RandonWeight_.AddEntriesFrom(_1, _repeated_RandonWeight_codec);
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
					RandonWeight_.AddEntriesFrom(_1, _repeated_RandonWeight_codec);
				}
				break;
			case 56u:
				MaxOrder = _1.ReadInt32();
				break;
			case 64u:
				BonusOrderCount = _1.ReadInt32();
				break;
			case 72u:
				BonusOrderRate = _1.ReadInt32();
				break;
			case 82u:
				if (BonusRandonWeight_ == CommonFields.DefaultWeightItems)
				{
					BonusRandonWeight_ = CommonFields.TempWeightItems;
					BonusRandonWeight_.AddEntriesFrom(_1, _repeated_BonusRandonWeight_codec);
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
					BonusRandonWeight_.AddEntriesFrom(_1, _repeated_BonusRandonWeight_codec);
				}
				break;
			case 88u:
				BonusOrderMaxCount = _1.ReadInt32();
				break;
			}
		}
	}
}
