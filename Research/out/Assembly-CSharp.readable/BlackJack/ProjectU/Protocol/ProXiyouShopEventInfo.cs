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
	public ProXiyouShopEventInfo(ProXiyouShopEventInfo p1)
		: this()
	{
		BaseInfo_ = ((p1.BaseInfo_ != null) ? p1.BaseInfo_.Clone() : null);
		ShopItems_ = p1.ShopItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouShopEventInfo Clone()
	{
		return new ProXiyouShopEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouShopEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouShopEventInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BaseInfo, p1.BaseInfo))
		{
			return false;
		}
		if (!ShopItems_.Equals(p1.ShopItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (BaseInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BaseInfo);
		}
		ShopItems_.WriteTo(p1, _repeated_ShopItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProXiyouShopEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BaseInfo_ != null)
		{
			if (BaseInfo_ == null)
			{
				BaseInfo_ = new ProXiyouEventInfo();
			}
			BaseInfo.MergeFrom(p1.BaseInfo);
		}
		ShopItems_.Add(p1.ShopItems_);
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
			case 10u:
				if (BaseInfo_ == null)
				{
					BaseInfo_ = new ProXiyouEventInfo();
				}
				p1.ReadMessage(BaseInfo_);
				break;
			case 18u:
				ShopItems_.AddEntriesFrom(p1, _repeated_ShopItems_codec);
				break;
			}
		}
	}
}
