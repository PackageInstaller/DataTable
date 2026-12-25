using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameAssistCharQueryReq : IMessage<BotGameAssistCharQueryReq>, IMessage, IEquatable<BotGameAssistCharQueryReq>, IDeepCloneable<BotGameAssistCharQueryReq>
{
	private static readonly MessageParser<BotGameAssistCharQueryReq> _parser = new MessageParser<BotGameAssistCharQueryReq>(() => new BotGameAssistCharQueryReq());

	private UnknownFieldSet _unknownFields;

	public const int AssistKeyFieldNumber = 2;

	private string AssistKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<BotGameAssistCharQueryReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string AssistKey
	{
		get
		{
			return AssistKey_;
		}
		set
		{
			AssistKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public BotGameAssistCharQueryReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameAssistCharQueryReq(BotGameAssistCharQueryReq p1)
		: this()
	{
		AssistKey_ = p1.AssistKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameAssistCharQueryReq Clone()
	{
		return new BotGameAssistCharQueryReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameAssistCharQueryReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameAssistCharQueryReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AssistKey != p1.AssistKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AssistKey.Length != 0)
		{
			num ^= AssistKey.GetHashCode();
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
		if (AssistKey.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(AssistKey);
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
		if (AssistKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AssistKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameAssistCharQueryReq p1)
	{
		if (p1 != null)
		{
			if (p1.AssistKey.Length != 0)
			{
				AssistKey = p1.AssistKey;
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
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				AssistKey = p1.ReadString();
			}
		}
	}
}
