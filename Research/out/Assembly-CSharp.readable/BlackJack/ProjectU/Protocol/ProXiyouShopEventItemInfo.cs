using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouShopEventItemInfo : IMessage<ProXiyouShopEventItemInfo>, IMessage, IEquatable<ProXiyouShopEventItemInfo>, IDeepCloneable<ProXiyouShopEventItemInfo>
{
	private static readonly MessageParser<ProXiyouShopEventItemInfo> _parser = new MessageParser<ProXiyouShopEventItemInfo>(() => new ProXiyouShopEventItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int PriceFieldNumber = 2;

	private int Price_;

	public const int BuyTimesFieldNumber = 3;

	private int BuyTimes_;

	public const int BuyTimesMaxFieldNumber = 4;

	private int BuyTimesMax_;

	public const int RelicFieldNumber = 5;

	private ProXiyouRelicInfo Relic_;

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouShopEventItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(362);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Price
	{
		get
		{
			return Price_;
		}
		set
		{
			Price_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BuyTimes
	{
		get
		{
			return BuyTimes_;
		}
		set
		{
			BuyTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BuyTimesMax
	{
		get
		{
			return BuyTimesMax_;
		}
		set
		{
			BuyTimesMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouRelicInfo Relic
	{
		get
		{
			return Relic_;
		}
		set
		{
			Relic_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouShopEventItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouShopEventItemInfo(ProXiyouShopEventItemInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		Price_ = p1.Price_;
		BuyTimes_ = p1.BuyTimes_;
		BuyTimesMax_ = p1.BuyTimesMax_;
		Relic_ = ((p1.Relic_ != null) ? p1.Relic_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouShopEventItemInfo Clone()
	{
		return new ProXiyouShopEventItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouShopEventItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouShopEventItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (Price != p1.Price)
		{
			return false;
		}
		if (BuyTimes != p1.BuyTimes)
		{
			return false;
		}
		if (BuyTimesMax != p1.BuyTimesMax)
		{
			return false;
		}
		if (!object.Equals(Relic, p1.Relic))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Price != 0)
		{
			num ^= Price.GetHashCode();
		}
		if (BuyTimes != 0)
		{
			num ^= BuyTimes.GetHashCode();
		}
		if (BuyTimesMax != 0)
		{
			num ^= BuyTimesMax.GetHashCode();
		}
		if (Relic_ != null)
		{
			num ^= Relic.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (Price != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Price);
		}
		if (BuyTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BuyTimes);
		}
		if (BuyTimesMax != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BuyTimesMax);
		}
		if (Relic_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(Relic);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Price != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Price);
		}
		if (BuyTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuyTimes);
		}
		if (BuyTimesMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuyTimesMax);
		}
		if (Relic_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Relic);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouShopEventItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Id != 0)
		{
			Id = p1.Id;
		}
		if (p1.Price != 0)
		{
			Price = p1.Price;
		}
		if (p1.BuyTimes != 0)
		{
			BuyTimes = p1.BuyTimes;
		}
		if (p1.BuyTimesMax != 0)
		{
			BuyTimesMax = p1.BuyTimesMax;
		}
		if (p1.Relic_ != null)
		{
			if (Relic_ == null)
			{
				Relic_ = new ProXiyouRelicInfo();
			}
			Relic.MergeFrom(p1.Relic);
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
			case 8u:
				Id = p1.ReadInt32();
				break;
			case 16u:
				Price = p1.ReadInt32();
				break;
			case 24u:
				BuyTimes = p1.ReadInt32();
				break;
			case 32u:
				BuyTimesMax = p1.ReadInt32();
				break;
			case 42u:
				if (Relic_ == null)
				{
					Relic_ = new ProXiyouRelicInfo();
				}
				p1.ReadMessage(Relic_);
				break;
			}
		}
	}
}
