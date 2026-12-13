using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWebInfoShowControl : IMessage<ProWebInfoShowControl>, IMessage, IEquatable<ProWebInfoShowControl>, IDeepCloneable<ProWebInfoShowControl>
{
	private static readonly MessageParser<ProWebInfoShowControl> _parser = new MessageParser<ProWebInfoShowControl>(() => new ProWebInfoShowControl());

	private UnknownFieldSet _unknownFields;

	public const int BeginTimeFieldNumber = 1;

	private long BeginTime_;

	public const int EndTimeFieldNumber = 2;

	private long EndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProWebInfoShowControl> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(184);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long BeginTime
	{
		get
		{
			return BeginTime_;
		}
		set
		{
			BeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWebInfoShowControl()
	{
	}

	[DebuggerNonUserCode]
	public ProWebInfoShowControl(ProWebInfoShowControl _1)
		: this()
	{
		BeginTime_ = _1.BeginTime_;
		EndTime_ = _1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWebInfoShowControl Clone()
	{
		return new ProWebInfoShowControl(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProWebInfoShowControl);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWebInfoShowControl _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BeginTime != _1.BeginTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BeginTime != 0L)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BeginTime != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(BeginTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(EndTime);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWebInfoShowControl _1)
	{
		if (_1 != null)
		{
			if (_1.BeginTime != 0L)
			{
				BeginTime = _1.BeginTime;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
			}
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
				BeginTime = _1.ReadInt64();
				break;
			case 16u:
				EndTime = _1.ReadInt64();
				break;
			}
		}
	}
}
