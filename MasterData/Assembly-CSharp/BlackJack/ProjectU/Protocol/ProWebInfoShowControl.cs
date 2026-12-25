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
	public ProWebInfoShowControl(ProWebInfoShowControl p1)
		: this()
	{
		BeginTime_ = p1.BeginTime_;
		EndTime_ = p1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWebInfoShowControl Clone()
	{
		return new ProWebInfoShowControl(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWebInfoShowControl);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWebInfoShowControl p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BeginTime != p1.BeginTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (BeginTime != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(BeginTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(EndTime);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProWebInfoShowControl p1)
	{
		if (p1 != null)
		{
			if (p1.BeginTime != 0L)
			{
				BeginTime = p1.BeginTime;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
			}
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
				BeginTime = p1.ReadInt64();
				break;
			case 16u:
				EndTime = p1.ReadInt64();
				break;
			}
		}
	}
}
