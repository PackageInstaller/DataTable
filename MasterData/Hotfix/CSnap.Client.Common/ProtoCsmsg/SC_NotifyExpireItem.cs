using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyExpireItem : IMessage<SC_NotifyExpireItem>, IMessage, IEquatable<SC_NotifyExpireItem>, IDeepCloneable<SC_NotifyExpireItem>
{
	private static readonly MessageParser<SC_NotifyExpireItem> _parser = new MessageParser<SC_NotifyExpireItem>(() => new SC_NotifyExpireItem());

	private UnknownFieldSet _unknownFields;

	public const int ExpireItemDataFieldNumber = 1;

	private static readonly FieldCodec<ExpireItemData> _repeated_expireItemData_codec = FieldCodec.ForMessage(10u, ProtoObject.ExpireItemData.Parser);

	private readonly RepeatedField<ExpireItemData> expireItemData_ = new RepeatedField<ExpireItemData>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyExpireItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ExpireItemData> ExpireItemData => expireItemData_;

	[DebuggerNonUserCode]
	public SC_NotifyExpireItem()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyExpireItem(SC_NotifyExpireItem other)
		: this()
	{
		expireItemData_ = other.expireItemData_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyExpireItem Clone()
	{
		return new SC_NotifyExpireItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyExpireItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyExpireItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!expireItemData_.Equals(other.expireItemData_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= expireItemData_.GetHashCode();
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
		expireItemData_.WriteTo(output, _repeated_expireItemData_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += expireItemData_.CalculateSize(_repeated_expireItemData_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyExpireItem other)
	{
		if (other != null)
		{
			expireItemData_.Add(other.expireItemData_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				expireItemData_.AddEntriesFrom(input, _repeated_expireItemData_codec);
			}
		}
	}
}
