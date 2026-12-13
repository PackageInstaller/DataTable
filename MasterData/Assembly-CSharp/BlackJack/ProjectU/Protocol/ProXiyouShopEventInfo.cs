using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouShopEventInfo : IMessage<ProXiyouShopEventInfo>, IMessage, IEquatable<ProXiyouShopEventInfo>, IDeepCloneable<ProXiyouShopEventInfo>
{
	private static readonly MessageParser<ProXiyouShopEventInfo> _parser = new MessageParser<ProXiyouShopEventInfo>(() => new ProXiyouShopEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int BaseInfoFieldNumber = 1;

	private ProXiyouEventInfo BaseInfo_;

	public const int ShopItemsFieldNumber = 2;

	private static readonly FieldCodec<ProXiyouShopEventItemInfo> _repeated_ShopItems_codec = FieldCodec.ForMessage(18u, ProXiyouShopEventItemInfo.Parser);

	private readonly RepeatedField<ProXiyouShopEventItemInfo> ShopItems_ = new RepeatedField<ProXiyouShopEventItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouShopEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(363);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProXiyouEventInfo BaseInfo
	{
		get
		{
			return BaseInfo_;
		}
		set
		{
			BaseInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProXiyouShopEventItemInfo> ShopItems => ShopItems_;

	[DebuggerNonUserCode]
	public ProXiyouShopEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouShopEventInfo(ProXiyouShopEventInfo _1)
		: this()
	{
		BaseInfo_ = ((_1.BaseInfo_ != null) ? _1.BaseInfo_.Clone() : null);
		ShopItems_ = _1.ShopItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouShopEventInfo Clone()
	{
		return new ProXiyouShopEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouShopEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouShopEventInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BaseInfo, _1.BaseInfo))
		{
			return false;
		}
		if (!ShopItems_.Equals(_1.ShopItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BaseInfo_ != null)
		{
			num ^= BaseInfo.GetHashCode();
		}
		num ^= ShopItems_.GetHashCode();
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
		if (BaseInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BaseInfo);
		}
		ShopItems_.WriteTo(_1, _repeated_ShopItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BaseInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BaseInfo);
		}
		num += ShopItems_.CalculateSize(_repeated_ShopItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouShopEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BaseInfo_ != null)
		{
			if (BaseInfo_ == null)
			{
				BaseInfo_ = new ProXiyouEventInfo();
			}
			BaseInfo.MergeFrom(_1.BaseInfo);
		}
		ShopItems_.Add(_1.ShopItems_);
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
			case 10u:
				if (BaseInfo_ == null)
				{
					BaseInfo_ = new ProXiyouEventInfo();
				}
				_1.ReadMessage(BaseInfo_);
				break;
			case 18u:
				ShopItems_.AddEntriesFrom(_1, _repeated_ShopItems_codec);
				break;
			}
		}
	}
}
