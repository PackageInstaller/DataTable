using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GMNotifyServerTime : IMessage<SC_GMNotifyServerTime>, IMessage, IEquatable<SC_GMNotifyServerTime>, IDeepCloneable<SC_GMNotifyServerTime>
{
	private static readonly MessageParser<SC_GMNotifyServerTime> _parser = new MessageParser<SC_GMNotifyServerTime>(() => new SC_GMNotifyServerTime());

	private UnknownFieldSet _unknownFields;

	public const int NowTimeFieldNumber = 1;

	private long nowTime_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_GMNotifyServerTime> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GmReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long NowTime
	{
		get
		{
			return nowTime_;
		}
		set
		{
			nowTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_GMNotifyServerTime()
	{
	}

	[DebuggerNonUserCode]
	public SC_GMNotifyServerTime(SC_GMNotifyServerTime other)
		: this()
	{
		nowTime_ = other.nowTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GMNotifyServerTime Clone()
	{
		return new SC_GMNotifyServerTime(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GMNotifyServerTime);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GMNotifyServerTime other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NowTime != other.NowTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NowTime != 0L)
		{
			num ^= NowTime.GetHashCode();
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
		if (NowTime != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(NowTime);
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
		if (NowTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NowTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GMNotifyServerTime other)
	{
		if (other != null)
		{
			if (other.NowTime != 0L)
			{
				NowTime = other.NowTime;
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
				NowTime = input.ReadInt64();
			}
		}
	}
}
