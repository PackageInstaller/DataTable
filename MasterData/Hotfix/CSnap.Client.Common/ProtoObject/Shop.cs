using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class Shop : IMessage<Shop>, IMessage, IEquatable<Shop>, IDeepCloneable<Shop>
{
	private static readonly MessageParser<Shop> _parser = new MessageParser<Shop>(() => new Shop());

	private UnknownFieldSet _unknownFields;

	public const int ShopIdFieldNumber = 1;

	private uint shopId_;

	public const int RefreshTimeFieldNumber = 3;

	private long refreshTime_;

	public const int RefreshCountFieldNumber = 4;

	private uint refreshCount_;

	public const int InitTimeFieldNumber = 5;

	private long initTime_;

	public const int ProductListFieldNumber = 6;

	private static readonly FieldCodec<Product> _repeated_productList_codec = FieldCodec.ForMessage(50u, Product.Parser);

	private readonly RepeatedField<Product> productList_ = new RepeatedField<Product>();

	public const int FreeRefreshTimesFieldNumber = 7;

	private int freeRefreshTimes_;

	public const int BoughtProductIdsFieldNumber = 8;

	private static readonly FieldCodec<uint> _repeated_boughtProductIds_codec = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> boughtProductIds_ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<Shop> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint ShopId
	{
		get
		{
			return shopId_;
		}
		set
		{
			shopId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long RefreshTime
	{
		get
		{
			return refreshTime_;
		}
		set
		{
			refreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint RefreshCount
	{
		get
		{
			return refreshCount_;
		}
		set
		{
			refreshCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long InitTime
	{
		get
		{
			return initTime_;
		}
		set
		{
			initTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<Product> ProductList => productList_;

	[DebuggerNonUserCode]
	public int FreeRefreshTimes
	{
		get
		{
			return freeRefreshTimes_;
		}
		set
		{
			freeRefreshTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BoughtProductIds => boughtProductIds_;

	[DebuggerNonUserCode]
	public Shop()
	{
	}

	[DebuggerNonUserCode]
	public Shop(Shop other)
		: this()
	{
		shopId_ = other.shopId_;
		refreshTime_ = other.refreshTime_;
		refreshCount_ = other.refreshCount_;
		initTime_ = other.initTime_;
		productList_ = other.productList_.Clone();
		freeRefreshTimes_ = other.freeRefreshTimes_;
		boughtProductIds_ = other.boughtProductIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public Shop Clone()
	{
		return new Shop(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as Shop);
	}

	[DebuggerNonUserCode]
	public bool Equals(Shop other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShopId != other.ShopId)
		{
			return false;
		}
		if (RefreshTime != other.RefreshTime)
		{
			return false;
		}
		if (RefreshCount != other.RefreshCount)
		{
			return false;
		}
		if (InitTime != other.InitTime)
		{
			return false;
		}
		if (!productList_.Equals(other.productList_))
		{
			return false;
		}
		if (FreeRefreshTimes != other.FreeRefreshTimes)
		{
			return false;
		}
		if (!boughtProductIds_.Equals(other.boughtProductIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ShopId != 0)
		{
			num ^= ShopId.GetHashCode();
		}
		if (RefreshTime != 0L)
		{
			num ^= RefreshTime.GetHashCode();
		}
		if (RefreshCount != 0)
		{
			num ^= RefreshCount.GetHashCode();
		}
		if (InitTime != 0L)
		{
			num ^= InitTime.GetHashCode();
		}
		num ^= productList_.GetHashCode();
		if (FreeRefreshTimes != 0)
		{
			num ^= FreeRefreshTimes.GetHashCode();
		}
		num ^= boughtProductIds_.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (ShopId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(ShopId);
		}
		if (RefreshTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(RefreshTime);
		}
		if (RefreshCount != 0)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(RefreshCount);
		}
		if (InitTime != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(InitTime);
		}
		productList_.WriteTo(output, _repeated_productList_codec);
		if (FreeRefreshTimes != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(FreeRefreshTimes);
		}
		boughtProductIds_.WriteTo(output, _repeated_boughtProductIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ShopId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ShopId);
		}
		if (RefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RefreshTime);
		}
		if (RefreshCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(RefreshCount);
		}
		if (InitTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InitTime);
		}
		num += productList_.CalculateSize(_repeated_productList_codec);
		if (FreeRefreshTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FreeRefreshTimes);
		}
		num += boughtProductIds_.CalculateSize(_repeated_boughtProductIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Shop other)
	{
		if (other != null)
		{
			if (other.ShopId != 0)
			{
				ShopId = other.ShopId;
			}
			if (other.RefreshTime != 0L)
			{
				RefreshTime = other.RefreshTime;
			}
			if (other.RefreshCount != 0)
			{
				RefreshCount = other.RefreshCount;
			}
			if (other.InitTime != 0L)
			{
				InitTime = other.InitTime;
			}
			productList_.Add(other.productList_);
			if (other.FreeRefreshTimes != 0)
			{
				FreeRefreshTimes = other.FreeRefreshTimes;
			}
			boughtProductIds_.Add(other.boughtProductIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ShopId = input.ReadUInt32();
				break;
			case 24u:
				RefreshTime = input.ReadInt64();
				break;
			case 32u:
				RefreshCount = input.ReadUInt32();
				break;
			case 40u:
				InitTime = input.ReadInt64();
				break;
			case 50u:
				productList_.AddEntriesFrom(input, _repeated_productList_codec);
				break;
			case 56u:
				FreeRefreshTimes = input.ReadInt32();
				break;
			case 64u:
			case 66u:
				boughtProductIds_.AddEntriesFrom(input, _repeated_boughtProductIds_codec);
				break;
			}
		}
	}
}
