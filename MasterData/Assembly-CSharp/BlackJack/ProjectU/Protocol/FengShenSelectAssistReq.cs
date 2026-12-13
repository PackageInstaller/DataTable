using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenSelectAssistReq : IMessage<FengShenSelectAssistReq>, IMessage, IEquatable<FengShenSelectAssistReq>, IDeepCloneable<FengShenSelectAssistReq>
{
	private static readonly MessageParser<FengShenSelectAssistReq> _parser = new MessageParser<FengShenSelectAssistReq>(() => new FengShenSelectAssistReq());

	private UnknownFieldSet _unknownFields;

	public const int AssistIdFieldNumber = 1;

	private int AssistId_;

	[DebuggerNonUserCode]
	public static MessageParser<FengShenSelectAssistReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AssistId
	{
		get
		{
			return AssistId_;
		}
		set
		{
			AssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FengShenSelectAssistReq()
	{
	}

	[DebuggerNonUserCode]
	public FengShenSelectAssistReq(FengShenSelectAssistReq _1)
		: this()
	{
		AssistId_ = _1.AssistId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenSelectAssistReq Clone()
	{
		return new FengShenSelectAssistReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FengShenSelectAssistReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenSelectAssistReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AssistId != _1.AssistId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AssistId != 0)
		{
			num ^= AssistId.GetHashCode();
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
		if (AssistId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AssistId);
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
		if (AssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FengShenSelectAssistReq _1)
	{
		if (_1 != null)
		{
			if (_1.AssistId != 0)
			{
				AssistId = _1.AssistId;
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
				AssistId = _1.ReadInt32();
			}
		}
	}
}
