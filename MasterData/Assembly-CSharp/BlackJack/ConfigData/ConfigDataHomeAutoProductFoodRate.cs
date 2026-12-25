using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeAutoProductFoodRate : IMessage<ConfigDataHomeAutoProductFoodRate>, IMessage, IEquatable<ConfigDataHomeAutoProductFoodRate>, IDeepCloneable<ConfigDataHomeAutoProductFoodRate>
{
	private static readonly MessageParser<ConfigDataHomeAutoProductFoodRate> _parser = new MessageParser<ConfigDataHomeAutoProductFoodRate>(() => new ConfigDataHomeAutoProductFoodRate());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PlantLevelFieldNumber = 3;

	private int PlantLevel_;

	public const int CookLevelFieldNumber = 4;

	private int CookLevel_;

	public const int RateProductFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_RateProduct_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> RateProduct_ = CommonFields.DefaultItemInfos;

	public const int ProductIntervalTimeFieldNumber = 6;

	private int ProductIntervalTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeAutoProductFoodRate> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeAutoProductFoodRateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PlantLevel
	{
		get
		{
			return PlantLevel_;
		}
		set
		{
			PlantLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CookLevel
	{
		get
		{
			return CookLevel_;
		}
		set
		{
			CookLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> RateProduct => RateProduct_;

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
	public ConfigDataHomeAutoProductFoodRate()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeAutoProductFoodRate(ConfigDataHomeAutoProductFoodRate p1)
		: this()
	{
		ID_ = p1.ID_;
		PlantLevel_ = p1.PlantLevel_;
		CookLevel_ = p1.CookLevel_;
		RateProduct_ = p1.RateProduct_.Clone();
		ProductIntervalTime_ = p1.ProductIntervalTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeAutoProductFoodRate Clone()
	{
		return new ConfigDataHomeAutoProductFoodRate(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeAutoProductFoodRate);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeAutoProductFoodRate p1)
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
		if (PlantLevel != p1.PlantLevel)
		{
			return false;
		}
		if (CookLevel != p1.CookLevel)
		{
			return false;
		}
		if (!RateProduct_.Equals(p1.RateProduct_))
		{
			return false;
		}
		if (ProductIntervalTime != p1.ProductIntervalTime)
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
		if (PlantLevel != 0)
		{
			num ^= PlantLevel.GetHashCode();
		}
		if (CookLevel != 0)
		{
			num ^= CookLevel.GetHashCode();
		}
		num ^= RateProduct_.GetHashCode();
		if (ProductIntervalTime != 0)
		{
			num ^= ProductIntervalTime.GetHashCode();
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
		if (PlantLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PlantLevel);
		}
		if (CookLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CookLevel);
		}
		RateProduct_.WriteTo(p1, _repeated_RateProduct_codec);
		if (ProductIntervalTime != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ProductIntervalTime);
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
		if (PlantLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlantLevel);
		}
		if (CookLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CookLevel);
		}
		num += RateProduct_.CalculateSize(_repeated_RateProduct_codec);
		if (ProductIntervalTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProductIntervalTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeAutoProductFoodRate p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PlantLevel != 0)
		{
			PlantLevel = p1.PlantLevel;
		}
		if (p1.CookLevel != 0)
		{
			CookLevel = p1.CookLevel;
		}
		if (RateProduct_ == CommonFields.DefaultItemInfos)
		{
			RateProduct_ = CommonFields.TempItemInfos;
			RateProduct_.Add(p1.RateProduct_);
			if (RateProduct_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				RateProduct_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			RateProduct_.Add(p1.RateProduct_);
		}
		if (p1.ProductIntervalTime != 0)
		{
			ProductIntervalTime = p1.ProductIntervalTime;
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
				PlantLevel = p1.ReadInt32();
				break;
			case 32u:
				CookLevel = p1.ReadInt32();
				break;
			case 42u:
				if (RateProduct_ == CommonFields.DefaultItemInfos)
				{
					RateProduct_ = CommonFields.TempItemInfos;
					RateProduct_.AddEntriesFrom(p1, _repeated_RateProduct_codec);
					if (RateProduct_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						RateProduct_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					RateProduct_.AddEntriesFrom(p1, _repeated_RateProduct_codec);
				}
				break;
			case 48u:
				ProductIntervalTime = p1.ReadInt32();
				break;
			}
		}
	}
}
