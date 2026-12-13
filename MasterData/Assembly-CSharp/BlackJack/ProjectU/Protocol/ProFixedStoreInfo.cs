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
	public ProFixedStoreInfo(ProFixedStoreInfo _1)
		: this()
	{
		StoreId_ = _1.StoreId_;
		FixedStoreItems_ = _1.FixedStoreItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFixedStoreInfo Clone()
	{
		return new ProFixedStoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFixedStoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFixedStoreInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StoreId != _1.StoreId)
		{
			return false;
		}
		if (!FixedStoreItems_.Equals(_1.FixedStoreItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (StoreId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StoreId);
		}
		FixedStoreItems_.WriteTo(_1, _repeated_FixedStoreItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProFixedStoreInfo _1)
	{
		if (_1 != null)
		{
			if (_1.StoreId != 0)
			{
				StoreId = _1.StoreId;
			}
			FixedStoreItems_.Add(_1.FixedStoreItems_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				StoreId = _1.ReadInt32();
				break;
			case 18u:
				FixedStoreItems_.AddEntriesFrom(_1, _repeated_FixedStoreItems_codec);
				break;
			}
		}
	}
}
