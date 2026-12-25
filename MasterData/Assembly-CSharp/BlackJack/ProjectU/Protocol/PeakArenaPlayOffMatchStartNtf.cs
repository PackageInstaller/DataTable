using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaPlayOffMatchStartNtf : IMessage<PeakArenaPlayOffMatchStartNtf>, IMessage, IEquatable<PeakArenaPlayOffMatchStartNtf>, IDeepCloneable<PeakArenaPlayOffMatchStartNtf>
{
	private static readonly MessageParser<PeakArenaPlayOffMatchStartNtf> _parser = new MessageParser<PeakArenaPlayOffMatchStartNtf>(() => new PeakArenaPlayOffMatchStartNtf());

	private UnknownFieldSet _unknownFields;

	public const int msgFieldNumber = 1;

	private string msg_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaPlayOffMatchStartNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(62);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string msg
	{
		get
		{
			return msg_;
		}
		set
		{
			msg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffMatchStartNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffMatchStartNtf(PeakArenaPlayOffMatchStartNtf p1)
		: this()
	{
		msg_ = p1.msg_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffMatchStartNtf Clone()
	{
		return new PeakArenaPlayOffMatchStartNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaPlayOffMatchStartNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPlayOffMatchStartNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (msg != p1.msg)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (msg.Length != 0)
		{
			num ^= msg.GetHashCode();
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
		if (msg.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(msg);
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
		if (msg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(msg);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaPlayOffMatchStartNtf p1)
	{
		if (p1 != null)
		{
			if (p1.msg.Length != 0)
			{
				msg = p1.msg;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				msg = p1.ReadString();
			}
		}
	}
}
