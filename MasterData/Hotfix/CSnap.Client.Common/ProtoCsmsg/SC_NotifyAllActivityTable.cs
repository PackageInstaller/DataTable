using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyAllActivityTable : IMessage<SC_NotifyAllActivityTable>, IMessage, IEquatable<SC_NotifyAllActivityTable>, IDeepCloneable<SC_NotifyAllActivityTable>
{
	private static readonly MessageParser<SC_NotifyAllActivityTable> _parser = new MessageParser<SC_NotifyAllActivityTable>(() => new SC_NotifyAllActivityTable());

	private UnknownFieldSet _unknownFields;

	public const int ActivityTableFieldNumber = 1;

	private static readonly FieldCodec<ActivityTable> _repeated_activityTable_codec = FieldCodec.ForMessage(10u, ProtoObject.ActivityTable.Parser);

	private readonly RepeatedField<ActivityTable> activityTable_ = new RepeatedField<ActivityTable>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyAllActivityTable> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ActivityTable> ActivityTable => activityTable_;

	[DebuggerNonUserCode]
	public SC_NotifyAllActivityTable()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllActivityTable(SC_NotifyAllActivityTable other)
		: this()
	{
		activityTable_ = other.activityTable_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllActivityTable Clone()
	{
		return new SC_NotifyAllActivityTable(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyAllActivityTable);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyAllActivityTable other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!activityTable_.Equals(other.activityTable_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= activityTable_.GetHashCode();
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
		activityTable_.WriteTo(output, _repeated_activityTable_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += activityTable_.CalculateSize(_repeated_activityTable_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyAllActivityTable other)
	{
		if (other != null)
		{
			activityTable_.Add(other.activityTable_);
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
				activityTable_.AddEntriesFrom(input, _repeated_activityTable_codec);
			}
		}
	}
}
