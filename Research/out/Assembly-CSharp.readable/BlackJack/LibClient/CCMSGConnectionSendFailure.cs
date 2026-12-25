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
	public CCMSGConnectionSendFailure(CCMSGConnectionSendFailure p1)
		: this()
	{
		MessageId_ = p1.MessageId_;
		ExceptionInfo_ = p1.ExceptionInfo_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CCMSGConnectionSendFailure Clone()
	{
		return new CCMSGConnectionSendFailure(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CCMSGConnectionSendFailure);
	}

	[DebuggerNonUserCode]
	public bool Equals(CCMSGConnectionSendFailure p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MessageId != p1.MessageId)
		{
			return false;
		}
		if (ExceptionInfo != p1.ExceptionInfo)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (MessageId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MessageId);
		}
		if (ExceptionInfo.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(ExceptionInfo);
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
	public void MergeFrom(CCMSGConnectionSendFailure p1)
	{
		if (p1 != null)
		{
			if (p1.MessageId != 0)
			{
				MessageId = p1.MessageId;
			}
			if (p1.ExceptionInfo.Length != 0)
			{
				ExceptionInfo = p1.ExceptionInfo;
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
				MessageId = p1.ReadInt32();
				break;
			case 18u:
				ExceptionInfo = p1.ReadString();
				break;
			}
		}
	}
}
