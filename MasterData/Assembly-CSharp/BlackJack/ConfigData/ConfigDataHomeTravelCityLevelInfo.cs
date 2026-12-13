using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelCityLevelInfo : IMessage<ConfigDataHomeTravelCityLevelInfo>, IMessage, IEquatable<ConfigDataHomeTravelCityLevelInfo>, IDeepCloneable<ConfigDataHomeTravelCityLevelInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelCityLevelInfo> _parser = new MessageParser<ConfigDataHomeTravelCityLevelInfo>(() => new ConfigDataHomeTravelCityLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CityIdFieldNumber = 3;

	private int CityId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int NextLevelNeedExpFieldNumber = 5;

	private int NextLevelNeedExp_;

	public const int DalegateCountLimitFieldNumber = 6;

	private int DalegateCountLimit_;

	public const int ProductFieldNumber = 7;

	private static readonly FieldCodec<ItemInfo> _repeated_Product_codec = FieldCodec.ForMessage(58u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Product_ = CommonFields.DefaultItemInfos;

	public const int ProductIntervalTimeFieldNumber = 8;

	private int ProductIntervalTime_;

	public const int ConsumeFoodFieldNumber = 9;

	private static readonly FieldCodec<ItemInfo> _repeated_ConsumeFood_codec = FieldCodec.ForMessage(74u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ConsumeFood_ = CommonFields.DefaultItemInfos;

	public const int ConsumeFoodIntervalTimeFieldNumber = 10;

	private int ConsumeFoodIntervalTime_;

	public const int CityExpFieldNumber = 11;

	private int CityExp_;

	public const int CityDalegateExpIntervalTimeFieldNumber = 12;

	private int CityDalegateExpIntervalTime_;

	public const int CharacterExpFieldNumber = 13;

	private int CharacterExp_;

	public const int CharacterExpIntervalTimeFieldNumber = 14;

	private int CharacterExpIntervalTime_;

	public const int Product2FieldNumber = 15;

	private int Product2_;

	public const int Product2IntervalTimeFieldNumber = 16;

	private int Product2IntervalTime_;

	public const int Product3FieldNumber = 17;

	private int Product3_;

	public const int Product3NeedTimeFieldNumber = 18;

	private int Product3NeedTime_;

	public const int PreviewFieldNumber = 19;

	private int Preview_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelCityLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelCityLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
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
	public int NextLevelNeedExp
	{
		get
		{
			return NextLevelNeedExp_;
		}
		set
		{
			NextLevelNeedExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DalegateCountLimit
	{
		get
		{
			return DalegateCountLimit_;
		}
		set
		{
			DalegateCountLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Product => Product_;

	[DebuggerNonUserCode]
	public int ProductIntervalTime
	{
		get
		{
			return ProductIntervalTime_;
		}
		set
		{
			ProductIntervalTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> ConsumeFood => ConsumeFood_;

	[DebuggerNonUserCode]
	public int ConsumeFoodIntervalTime
	{
		get
		{
			return ConsumeFoodIntervalTime_;
		}
		set
		{
			ConsumeFoodIntervalTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CityExp
	{
		get
		{
			return CityExp_;
		}
		set
		{
			CityExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CityDalegateExpIntervalTime
	{
		get
		{
			return CityDalegateExpIntervalTime_;
		}
		set
		{
			CityDalegateExpIntervalTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterExp
	{
		get
		{
			return CharacterExp_;
		}
		set
		{
			CharacterExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterExpIntervalTime
	{
		get
		{
			return CharacterExpIntervalTime_;
		}
		set
		{
			CharacterExpIntervalTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Product2
	{
		get
		{
			return Product2_;
		}
		set
		{
			Product2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Product2IntervalTime
	{
		get
		{
			return Product2IntervalTime_;
		}
		set
		{
			Product2IntervalTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Product3
	{
		get
		{
			return Product3_;
		}
		set
		{
			Product3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Product3NeedTime
	{
		get
		{
			return Product3NeedTime_;
		}
		set
		{
			Product3NeedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Preview
	{
		get
		{
			return Preview_;
		}
		set
		{
			Preview_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCityLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCityLevelInfo(ConfigDataHomeTravelCityLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CityId_ = _1.CityId_;
		Level_ = _1.Level_;
		NextLevelNeedExp_ = _1.NextLevelNeedExp_;
		DalegateCountLimit_ = _1.DalegateCountLimit_;
		Product_ = _1.Product_.Clone();
		ProductIntervalTime_ = _1.ProductIntervalTime_;
		ConsumeFood_ = _1.ConsumeFood_.Clone();
		ConsumeFoodIntervalTime_ = _1.ConsumeFoodIntervalTime_;
		CityExp_ = _1.CityExp_;
		CityDalegateExpIntervalTime_ = _1.CityDalegateExpIntervalTime_;
		CharacterExp_ = _1.CharacterExp_;
		CharacterExpIntervalTime_ = _1.CharacterExpIntervalTime_;
		Product2_ = _1.Product2_;
		Product2IntervalTime_ = _1.Product2IntervalTime_;
		Product3_ = _1.Product3_;
		Product3NeedTime_ = _1.Product3NeedTime_;
		Preview_ = _1.Preview_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCityLevelInfo Clone()
	{
		return new ConfigDataHomeTravelCityLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeTravelCityLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelCityLevelInfo _1)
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
		if (CityId != _1.CityId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (NextLevelNeedExp != _1.NextLevelNeedExp)
		{
			return false;
		}
		if (DalegateCountLimit != _1.DalegateCountLimit)
		{
			return false;
		}
		if (!Product_.Equals(_1.Product_))
		{
			return false;
		}
		if (ProductIntervalTime != _1.ProductIntervalTime)
		{
			return false;
		}
		if (!ConsumeFood_.Equals(_1.ConsumeFood_))
		{
			return false;
		}
		if (ConsumeFoodIntervalTime != _1.ConsumeFoodIntervalTime)
		{
			return false;
		}
		if (CityExp != _1.CityExp)
		{
			return false;
		}
		if (CityDalegateExpIntervalTime != _1.CityDalegateExpIntervalTime)
		{
			return false;
		}
		if (CharacterExp != _1.CharacterExp)
		{
			return false;
		}
		if (CharacterExpIntervalTime != _1.CharacterExpIntervalTime)
		{
			return false;
		}
		if (Product2 != _1.Product2)
		{
			return false;
		}
		if (Product2IntervalTime != _1.Product2IntervalTime)
		{
			return false;
		}
		if (Product3 != _1.Product3)
		{
			return false;
		}
		if (Product3NeedTime != _1.Product3NeedTime)
		{
			return false;
		}
		if (Preview != _1.Preview)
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
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (NextLevelNeedExp != 0)
		{
			num ^= NextLevelNeedExp.GetHashCode();
		}
		if (DalegateCountLimit != 0)
		{
			num ^= DalegateCountLimit.GetHashCode();
		}
		num ^= Product_.GetHashCode();
		if (ProductIntervalTime != 0)
		{
			num ^= ProductIntervalTime.GetHashCode();
		}
		num ^= ConsumeFood_.GetHashCode();
		if (ConsumeFoodIntervalTime != 0)
		{
			num ^= ConsumeFoodIntervalTime.GetHashCode();
		}
		if (CityExp != 0)
		{
			num ^= CityExp.GetHashCode();
		}
		if (CityDalegateExpIntervalTime != 0)
		{
			num ^= CityDalegateExpIntervalTime.GetHashCode();
		}
		if (CharacterExp != 0)
		{
			num ^= CharacterExp.GetHashCode();
		}
		if (CharacterExpIntervalTime != 0)
		{
			num ^= CharacterExpIntervalTime.GetHashCode();
		}
		if (Product2 != 0)
		{
			num ^= Product2.GetHashCode();
		}
		if (Product2IntervalTime != 0)
		{
			num ^= Product2IntervalTime.GetHashCode();
		}
		if (Product3 != 0)
		{
			num ^= Product3.GetHashCode();
		}
		if (Product3NeedTime != 0)
		{
			num ^= Product3NeedTime.GetHashCode();
		}
		if (Preview != 0)
		{
			num ^= Preview.GetHashCode();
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
		if (CityId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CityId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (NextLevelNeedExp != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NextLevelNeedExp);
		}
		if (DalegateCountLimit != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DalegateCountLimit);
		}
		Product_.WriteTo(_1, _repeated_Product_codec);
		if (ProductIntervalTime != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ProductIntervalTime);
		}
		ConsumeFood_.WriteTo(_1, _repeated_ConsumeFood_codec);
		if (ConsumeFoodIntervalTime != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(ConsumeFoodIntervalTime);
		}
		if (CityExp != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(CityExp);
		}
		if (CityDalegateExpIntervalTime != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(CityDalegateExpIntervalTime);
		}
		if (CharacterExp != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(CharacterExp);
		}
		if (CharacterExpIntervalTime != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(CharacterExpIntervalTime);
		}
		if (Product2 != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(Product2);
		}
		if (Product2IntervalTime != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(Product2IntervalTime);
		}
		if (Product3 != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(Product3);
		}
		if (Product3NeedTime != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(Product3NeedTime);
		}
		if (Preview != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(Preview);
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
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (NextLevelNeedExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextLevelNeedExp);
		}
		if (DalegateCountLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DalegateCountLimit);
		}
		num += Product_.CalculateSize(_repeated_Product_codec);
		if (ProductIntervalTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProductIntervalTime);
		}
		num += ConsumeFood_.CalculateSize(_repeated_ConsumeFood_codec);
		if (ConsumeFoodIntervalTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsumeFoodIntervalTime);
		}
		if (CityExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityExp);
		}
		if (CityDalegateExpIntervalTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityDalegateExpIntervalTime);
		}
		if (CharacterExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExp);
		}
		if (CharacterExpIntervalTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExpIntervalTime);
		}
		if (Product2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Product2);
		}
		if (Product2IntervalTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Product2IntervalTime);
		}
		if (Product3 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Product3);
		}
		if (Product3NeedTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Product3NeedTime);
		}
		if (Preview != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Preview);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelCityLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CityId != 0)
		{
			CityId = _1.CityId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.NextLevelNeedExp != 0)
		{
			NextLevelNeedExp = _1.NextLevelNeedExp;
		}
		if (_1.DalegateCountLimit != 0)
		{
			DalegateCountLimit = _1.DalegateCountLimit;
		}
		if (Product_ == CommonFields.DefaultItemInfos)
		{
			Product_ = CommonFields.TempItemInfos;
			Product_.Add(_1.Product_);
			if (Product_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Product_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Product_.Add(_1.Product_);
		}
		if (_1.ProductIntervalTime != 0)
		{
			ProductIntervalTime = _1.ProductIntervalTime;
		}
		if (ConsumeFood_ == CommonFields.DefaultItemInfos)
		{
			ConsumeFood_ = CommonFields.TempItemInfos;
			ConsumeFood_.Add(_1.ConsumeFood_);
			if (ConsumeFood_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				ConsumeFood_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			ConsumeFood_.Add(_1.ConsumeFood_);
		}
		if (_1.ConsumeFoodIntervalTime != 0)
		{
			ConsumeFoodIntervalTime = _1.ConsumeFoodIntervalTime;
		}
		if (_1.CityExp != 0)
		{
			CityExp = _1.CityExp;
		}
		if (_1.CityDalegateExpIntervalTime != 0)
		{
			CityDalegateExpIntervalTime = _1.CityDalegateExpIntervalTime;
		}
		if (_1.CharacterExp != 0)
		{
			CharacterExp = _1.CharacterExp;
		}
		if (_1.CharacterExpIntervalTime != 0)
		{
			CharacterExpIntervalTime = _1.CharacterExpIntervalTime;
		}
		if (_1.Product2 != 0)
		{
			Product2 = _1.Product2;
		}
		if (_1.Product2IntervalTime != 0)
		{
			Product2IntervalTime = _1.Product2IntervalTime;
		}
		if (_1.Product3 != 0)
		{
			Product3 = _1.Product3;
		}
		if (_1.Product3NeedTime != 0)
		{
			Product3NeedTime = _1.Product3NeedTime;
		}
		if (_1.Preview != 0)
		{
			Preview = _1.Preview;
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
				CityId = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
				NextLevelNeedExp = _1.ReadInt32();
				break;
			case 48u:
				DalegateCountLimit = _1.ReadInt32();
				break;
			case 58u:
				if (Product_ == CommonFields.DefaultItemInfos)
				{
					Product_ = CommonFields.TempItemInfos;
					Product_.AddEntriesFrom(_1, _repeated_Product_codec);
					if (Product_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Product_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Product_.AddEntriesFrom(_1, _repeated_Product_codec);
				}
				break;
			case 64u:
				ProductIntervalTime = _1.ReadInt32();
				break;
			case 74u:
				if (ConsumeFood_ == CommonFields.DefaultItemInfos)
				{
					ConsumeFood_ = CommonFields.TempItemInfos;
					ConsumeFood_.AddEntriesFrom(_1, _repeated_ConsumeFood_codec);
					if (ConsumeFood_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						ConsumeFood_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					ConsumeFood_.AddEntriesFrom(_1, _repeated_ConsumeFood_codec);
				}
				break;
			case 80u:
				ConsumeFoodIntervalTime = _1.ReadInt32();
				break;
			case 88u:
				CityExp = _1.ReadInt32();
				break;
			case 96u:
				CityDalegateExpIntervalTime = _1.ReadInt32();
				break;
			case 104u:
				CharacterExp = _1.ReadInt32();
				break;
			case 112u:
				CharacterExpIntervalTime = _1.ReadInt32();
				break;
			case 120u:
				Product2 = _1.ReadInt32();
				break;
			case 128u:
				Product2IntervalTime = _1.ReadInt32();
				break;
			case 136u:
				Product3 = _1.ReadInt32();
				break;
			case 144u:
				Product3NeedTime = _1.ReadInt32();
				break;
			case 152u:
				Preview = _1.ReadInt32();
				break;
			}
		}
	}
}
