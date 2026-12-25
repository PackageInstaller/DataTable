using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouWayPointShopBuyReq : IMessage<XiyouWayPointShopBuyReq>, IMessage, IEquatable<XiyouWayPointShopBuyReq>, IDeepCloneable<XiyouWayPointShopBuyReq>
{
	private static readonly MessageParser<XiyouWayPointShopBuyReq> _parser = new MessageParser<XiyouWayPointShopBuyReq>(() => new XiyouWayPointShopBuyReq());

	private UnknownFieldSet _unknownFields;

	public const int ShopItemIdFieldNumber = 1;

	private int ShopItemId_;

	public const int ParamsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Params_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<XiyouWayPointShopBuyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public XiyouWayPointShopBuyReq()
	{
	}

	[DebuggerNonUserCode]
	public XiyouWayPointShopBuyReq(XiyouWayPointShopBuyReq p1)
		: this()
	{
		ShopItemId_ = p1.ShopItemId_;
		Params_ = p1.Params_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouWayPointShopBuyReq Clone()
	{
		return new XiyouWayPointShopBuyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouWayPointShopBuyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouWayPointShopBuyReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (ShopItemId != 0)
		{
			p1.WriteRawTag(8);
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
	public void MergeFrom(XiyouWayPointShopBuyReq p1)
	{
		if (p1 != null)
		{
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
				ShopItemId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				Params_.AddEntriesFrom(p1, _repeated_Params_codec);
				break;
			}
		}
	}
}
