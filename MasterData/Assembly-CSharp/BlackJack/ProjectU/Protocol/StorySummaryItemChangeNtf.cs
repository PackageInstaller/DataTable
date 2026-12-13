using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class StorySummaryItemChangeNtf : IMessage<StorySummaryItemChangeNtf>, IMessage, IEquatable<StorySummaryItemChangeNtf>, IDeepCloneable<StorySummaryItemChangeNtf>
{
	private static readonly MessageParser<StorySummaryItemChangeNtf> _parser = new MessageParser<StorySummaryItemChangeNtf>(() => new StorySummaryItemChangeNtf());

	private UnknownFieldSet _unknownFields;

	public const int ItemInfosFieldNumber = 1;

	private static readonly FieldCodec<ProStorySummaryItemOfClientInfo> _repeated_ItemInfos_codec = FieldCodec.ForMessage(10u, ProStorySummaryItemOfClientInfo.Parser);

	private readonly RepeatedField<ProStorySummaryItemOfClientInfo> ItemInfos_ = new RepeatedField<ProStorySummaryItemOfClientInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<StorySummaryItemChangeNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => StorySummaryReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProStorySummaryItemOfClientInfo> ItemInfos => ItemInfos_;

	[DebuggerNonUserCode]
	public StorySummaryItemChangeNtf()
	{
	}

	[DebuggerNonUserCode]
	public StorySummaryItemChangeNtf(StorySummaryItemChangeNtf _1)
		: this()
	{
		ItemInfos_ = _1.ItemInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StorySummaryItemChangeNtf Clone()
	{
		return new StorySummaryItemChangeNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as StorySummaryItemChangeNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(StorySummaryItemChangeNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!ItemInfos_.Equals(_1.ItemInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ItemInfos_.GetHashCode();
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
		ItemInfos_.WriteTo(_1, _repeated_ItemInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ItemInfos_.CalculateSize(_repeated_ItemInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StorySummaryItemChangeNtf _1)
	{
		if (_1 != null)
		{
			ItemInfos_.Add(_1.ItemInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ItemInfos_.AddEntriesFrom(_1, _repeated_ItemInfos_codec);
			}
		}
	}
}
