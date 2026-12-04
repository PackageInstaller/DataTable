using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyDailyReset : IMessage<SC_NotifyDailyReset>, IMessage, IEquatable<SC_NotifyDailyReset>, IDeepCloneable<SC_NotifyDailyReset>
{
	private static readonly MessageParser<SC_NotifyDailyReset> _parser = new MessageParser<SC_NotifyDailyReset>(() => new SC_NotifyDailyReset());

	private UnknownFieldSet _unknownFields;

	public const int LastDailyResetTimeFieldNumber = 1;

	private long lastDailyResetTime_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyDailyReset> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long LastDailyResetTime
	{
		get
		{
			return lastDailyResetTime_;
		}
		set
		{
			lastDailyResetTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyDailyReset()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyDailyReset(SC_NotifyDailyReset other)
		: this()
	{
		lastDailyResetTime_ = other.lastDailyResetTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyDailyReset Clone()
	{
		return new SC_NotifyDailyReset(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyDailyReset);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyDailyReset other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LastDailyResetTime != other.LastDailyResetTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LastDailyResetTime != 0L)
		{
			num ^= LastDailyResetTime.GetHashCode();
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
		if (LastDailyResetTime != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(LastDailyResetTime);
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
		if (LastDailyResetTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastDailyResetTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyDailyReset other)
	{
		if (other != null)
		{
			if (other.LastDailyResetTime != 0L)
			{
				LastDailyResetTime = other.LastDailyResetTime;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				LastDailyResetTime = input.ReadInt64();
			}
		}
	}
}
