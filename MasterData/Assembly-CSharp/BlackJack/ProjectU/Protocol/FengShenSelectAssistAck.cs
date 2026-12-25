using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenSelectAssistAck : IMessage<FengShenSelectAssistAck>, IMessage, IEquatable<FengShenSelectAssistAck>, IDeepCloneable<FengShenSelectAssistAck>
{
	private static readonly MessageParser<FengShenSelectAssistAck> _parser = new MessageParser<FengShenSelectAssistAck>(() => new FengShenSelectAssistAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AssistIdFieldNumber = 2;

	private int AssistId_;

	[DebuggerNonUserCode]
	public static MessageParser<FengShenSelectAssistAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public FengShenSelectAssistAck()
	{
	}

	[DebuggerNonUserCode]
	public FengShenSelectAssistAck(FengShenSelectAssistAck p1)
		: this()
	{
		Result_ = p1.Result_;
		AssistId_ = p1.AssistId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenSelectAssistAck Clone()
	{
		return new FengShenSelectAssistAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FengShenSelectAssistAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenSelectAssistAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (AssistId != 0)
		{
			p1.WriteRawTag(16);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(FengShenSelectAssistAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				AssistId = p1.ReadInt32();
				break;
			}
		}
	}
}
