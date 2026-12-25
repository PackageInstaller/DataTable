using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BackFlowActivityStatusNtf : IMessage<BackFlowActivityStatusNtf>, IMessage, IEquatable<BackFlowActivityStatusNtf>, IDeepCloneable<BackFlowActivityStatusNtf>
{
	private static readonly MessageParser<BackFlowActivityStatusNtf> _parser = new MessageParser<BackFlowActivityStatusNtf>(() => new BackFlowActivityStatusNtf());

	private UnknownFieldSet _unknownFields;

	public const int ClosedFieldNumber = 1;

	private bool Closed_;

	[DebuggerNonUserCode]
	public static MessageParser<BackFlowActivityStatusNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool Closed
	{
		get
		{
			return Closed_;
		}
		set
		{
			Closed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BackFlowActivityStatusNtf()
	{
	}

	[DebuggerNonUserCode]
	public BackFlowActivityStatusNtf(BackFlowActivityStatusNtf p1)
		: this()
	{
		Closed_ = p1.Closed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BackFlowActivityStatusNtf Clone()
	{
		return new BackFlowActivityStatusNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BackFlowActivityStatusNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BackFlowActivityStatusNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Closed != p1.Closed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Closed)
		{
			num ^= Closed.GetHashCode();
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
		if (Closed)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(Closed);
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
		if (Closed)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BackFlowActivityStatusNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Closed)
			{
				Closed = p1.Closed;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Closed = p1.ReadBool();
			}
		}
	}
}
