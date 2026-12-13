using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.LibClient;

public sealed class CCMSGConnectionSendFailure : IMessage<CCMSGConnectionSendFailure>, IMessage, IEquatable<CCMSGConnectionSendFailure>, IDeepCloneable<CCMSGConnectionSendFailure>
{
	private static readonly MessageParser<CCMSGConnectionSendFailure> _parser = new MessageParser<CCMSGConnectionSendFailure>(() => new CCMSGConnectionSendFailure());

	private UnknownFieldSet _unknownFields;

	public const int MessageIdFieldNumber = 1;

	private int MessageId_;

	public const int ExceptionInfoFieldNumber = 2;

	private string ExceptionInfo_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<CCMSGConnectionSendFailure> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CCMSGReflection.Descriptor.MessageTypes.get_Item(3);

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
	public string ExceptionInfo
	{
		get
		{
			return ExceptionInfo_;
		}
		set
		{
			ExceptionInfo_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CCMSGConnectionSendFailure()
	{
	}

	[DebuggerNonUserCode]
	public CCMSGConnectionSendFailure(CCMSGConnectionSendFailure _1)
		: this()
	{
		MessageId_ = _1.MessageId_;
		ExceptionInfo_ = _1.ExceptionInfo_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CCMSGConnectionSendFailure Clone()
	{
		return new CCMSGConnectionSendFailure(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CCMSGConnectionSendFailure);
	}

	[DebuggerNonUserCode]
	public bool Equals(CCMSGConnectionSendFailure _1)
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
		if (ExceptionInfo != _1.ExceptionInfo)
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
		if (ExceptionInfo.Length != 0)
		{
			num ^= ExceptionInfo.GetHashCode();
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
		if (ExceptionInfo.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(ExceptionInfo);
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
		if (ExceptionInfo.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ExceptionInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CCMSGConnectionSendFailure _1)
	{
		if (_1 != null)
		{
			if (_1.MessageId != 0)
			{
				MessageId = _1.MessageId;
			}
			if (_1.ExceptionInfo.Length != 0)
			{
				ExceptionInfo = _1.ExceptionInfo;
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
				MessageId = _1.ReadInt32();
				break;
			case 18u:
				ExceptionInfo = _1.ReadString();
				break;
			}
		}
	}
}
