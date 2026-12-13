using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.LibClient;

public sealed class CCMSGConnectionFailure : IMessage<CCMSGConnectionFailure>, IMessage, IEquatable<CCMSGConnectionFailure>, IDeepCloneable<CCMSGConnectionFailure>
{
	private static readonly MessageParser<CCMSGConnectionFailure> _parser = new MessageParser<CCMSGConnectionFailure>(() => new CCMSGConnectionFailure());

	private UnknownFieldSet _unknownFields;

	public const int MessageIdFieldNumber = 1;

	private int MessageId_;

	[DebuggerNonUserCode]
	public static MessageParser<CCMSGConnectionFailure> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CCMSGReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MessageId
	{
		get
		{
			return MessageId_;
		}
		set
		{
			MessageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CCMSGConnectionFailure()
	{
	}

	[DebuggerNonUserCode]
	public CCMSGConnectionFailure(CCMSGConnectionFailure _1)
		: this()
	{
		MessageId_ = _1.MessageId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CCMSGConnectionFailure Clone()
	{
		return new CCMSGConnectionFailure(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CCMSGConnectionFailure);
	}

	[DebuggerNonUserCode]
	public bool Equals(CCMSGConnectionFailure _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MessageId != _1.MessageId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MessageId != 0)
		{
			num ^= MessageId.GetHashCode();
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
		if (MessageId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MessageId);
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
		if (MessageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MessageId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CCMSGConnectionFailure _1)
	{
		if (_1 != null)
		{
			if (_1.MessageId != 0)
			{
				MessageId = _1.MessageId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				MessageId = _1.ReadInt32();
			}
		}
	}
}
