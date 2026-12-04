using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UrgentNotice : IMessage<SC_UrgentNotice>, IMessage, IEquatable<SC_UrgentNotice>, IDeepCloneable<SC_UrgentNotice>
{
	private static readonly MessageParser<SC_UrgentNotice> _parser = new MessageParser<SC_UrgentNotice>(() => new SC_UrgentNotice());

	private UnknownFieldSet _unknownFields;

	public const int UrgentNoticeListFieldNumber = 1;

	private static readonly FieldCodec<UrgentNotice> _repeated_urgentNoticeList_codec = FieldCodec.ForMessage(10u, UrgentNotice.Parser);

	private readonly RepeatedField<UrgentNotice> urgentNoticeList_ = new RepeatedField<UrgentNotice>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_UrgentNotice> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UrgentNotice> UrgentNoticeList => urgentNoticeList_;

	[DebuggerNonUserCode]
	public SC_UrgentNotice()
	{
	}

	[DebuggerNonUserCode]
	public SC_UrgentNotice(SC_UrgentNotice other)
		: this()
	{
		urgentNoticeList_ = other.urgentNoticeList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UrgentNotice Clone()
	{
		return new SC_UrgentNotice(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UrgentNotice);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UrgentNotice other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!urgentNoticeList_.Equals(other.urgentNoticeList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= urgentNoticeList_.GetHashCode();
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
		urgentNoticeList_.WriteTo(output, _repeated_urgentNoticeList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += urgentNoticeList_.CalculateSize(_repeated_urgentNoticeList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UrgentNotice other)
	{
		if (other != null)
		{
			urgentNoticeList_.Add(other.urgentNoticeList_);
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
				urgentNoticeList_.AddEntriesFrom(input, _repeated_urgentNoticeList_codec);
			}
		}
	}
}
