using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouWayPointShopBuyAck : IMessage<XiyouWayPointShopBuyAck>, IMessage, IEquatable<XiyouWayPointShopBuyAck>, IDeepCloneable<XiyouWayPointShopBuyAck>
{
	private static readonly MessageParser<XiyouWayPointShopBuyAck> _parser = new MessageParser<XiyouWayPointShopBuyAck>(() => new XiyouWayPointShopBuyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ShopItemIdFieldNumber = 2;

	private int ShopItemId_;

	public const int ParamsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> Params_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<XiyouWayPointShopBuyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShopItemId
	{
		get
		{
			return ShopItemId_;
		}
		set
		{
			ShopItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Params => Params_;

	[DebuggerNonUserCode]
	public XiyouWayPointShopBuyAck()
	{
	}

	[DebuggerNonUserCode]
	public XiyouWayPointShopBuyAck(XiyouWayPointShopBuyAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ShopItemId_ = p1.ShopItemId_;
		Params_ = p1.Params_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouWayPointShopBuyAck Clone()
	{
		return new XiyouWayPointShopBuyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouWayPointShopBuyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouWayPointShopBuyAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (ShopItemId != p1.ShopItemId)
		{
			return false;
		}
		if (!Params_.Equals(p1.Params_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (ShopItemId != 0)
		{
			num ^= ShopItemId.GetHashCode();
		}
		num ^= Params_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ShopItemId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ShopItemId);
		}
		Params_.WriteTo(p1, _repeated_Params_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ShopItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShopItemId);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouWayPointShopBuyAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ShopItemId != 0)
			{
				ShopItemId = p1.ShopItemId;
			}
			Params_.Add(p1.Params_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				ShopItemId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				Params_.AddEntriesFrom(p1, _repeated_Params_codec);
				break;
			}
		}
	}
}
