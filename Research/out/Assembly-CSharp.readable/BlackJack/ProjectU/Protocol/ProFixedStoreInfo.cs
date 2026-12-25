using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFixedStoreInfo : IMessage<ProFixedStoreInfo>, IMessage, IEquatable<ProFixedStoreInfo>, IDeepCloneable<ProFixedStoreInfo>
{
	private static readonly MessageParser<ProFixedStoreInfo> _parser = new MessageParser<ProFixedStoreInfo>(() => new ProFixedStoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int StoreIdFieldNumber = 1;

	private int StoreId_;

	public const int FixedStoreItemsFieldNumber = 2;

	private static readonly FieldCodec<ProFixedStoreItemInfo> _repeated_FixedStoreItems_codec = FieldCodec.ForMessage(18u, ProFixedStoreItemInfo.Parser);

	private readonly RepeatedField<ProFixedStoreItemInfo> FixedStoreItems_ = new RepeatedField<ProFixedStoreItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFixedStoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(110);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StoreId
	{
		get
		{
			return StoreId_;
		}
		set
		{
			StoreId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFixedStoreItemInfo> FixedStoreItems => FixedStoreItems_;

	[DebuggerNonUserCode]
	public ProFixedStoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFixedStoreInfo(ProFixedStoreInfo p1)
		: this()
	{
		StoreId_ = p1.StoreId_;
		FixedStoreItems_ = p1.FixedStoreItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFixedStoreInfo Clone()
	{
		return new ProFixedStoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFixedStoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFixedStoreInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (StoreId != p1.StoreId)
		{
			return false;
		}
		if (!FixedStoreItems_.Equals(p1.FixedStoreItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StoreId != 0)
		{
			num ^= StoreId.GetHashCode();
		}
		num ^= FixedStoreItems_.GetHashCode();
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
		if (StoreId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(StoreId);
		}
		FixedStoreItems_.WriteTo(p1, _repeated_FixedStoreItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (StoreId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreId);
		}
		num += FixedStoreItems_.CalculateSize(_repeated_FixedStoreItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFixedStoreInfo p1)
	{
		if (p1 != null)
		{
			if (p1.StoreId != 0)
			{
				StoreId = p1.StoreId;
			}
			FixedStoreItems_.Add(p1.FixedStoreItems_);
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
				StoreId = p1.ReadInt32();
				break;
			case 18u:
				FixedStoreItems_.AddEntriesFrom(p1, _repeated_FixedStoreItems_codec);
				break;
			}
		}
	}
}
