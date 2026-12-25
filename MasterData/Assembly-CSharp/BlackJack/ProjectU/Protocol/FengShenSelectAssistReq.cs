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
	public FengShenSelectAssistReq(FengShenSelectAssistReq p1)
		: this()
	{
		AssistId_ = p1.AssistId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenSelectAssistReq Clone()
	{
		return new FengShenSelectAssistReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FengShenSelectAssistReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenSelectAssistReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AssistId != p1.AssistId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (AssistId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(AssistId);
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
	public void MergeFrom(FengShenSelectAssistReq p1)
	{
		if (p1 != null)
		{
			if (p1.AssistId != 0)
			{
				AssistId = p1.AssistId;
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
				AssistId = p1.ReadInt32();
			}
		}
	}
}
