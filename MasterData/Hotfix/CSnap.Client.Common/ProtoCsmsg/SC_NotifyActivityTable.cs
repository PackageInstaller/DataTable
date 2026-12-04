using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyActivityTable : IMessage<SC_NotifyActivityTable>, IMessage, IEquatable<SC_NotifyActivityTable>, IDeepCloneable<SC_NotifyActivityTable>
{
	private static readonly MessageParser<SC_NotifyActivityTable> _parser = new MessageParser<SC_NotifyActivityTable>(() => new SC_NotifyActivityTable());

	private UnknownFieldSet _unknownFields;

	public const int ActivityTableFieldNumber = 1;

	private ActivityTable activityTable_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyActivityTable> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ActivityTable ActivityTable
	{
		get
		{
			return activityTable_;
		}
		set
		{
			activityTable_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyActivityTable()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyActivityTable(SC_NotifyActivityTable other)
		: this()
	{
		activityTable_ = ((other.activityTable_ != null) ? other.activityTable_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyActivityTable Clone()
	{
		return new SC_NotifyActivityTable(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyActivityTable);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyActivityTable other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ActivityTable, other.ActivityTable))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (activityTable_ != null)
		{
			num ^= ActivityTable.GetHashCode();
		}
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
		if (activityTable_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(ActivityTable);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (activityTable_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ActivityTable);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyActivityTable other)
	{
		if (other == null)
		{
			return;
		}
		if (other.activityTable_ != null)
		{
			if (activityTable_ == null)
			{
				ActivityTable = new ActivityTable();
			}
			ActivityTable.MergeFrom(other.ActivityTable);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				continue;
			}
			if (activityTable_ == null)
			{
				ActivityTable = new ActivityTable();
			}
			input.ReadMessage(ActivityTable);
		}
	}
}
