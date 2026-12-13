using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameAssistSelectCharReq : IMessage<BotGameAssistSelectCharReq>, IMessage, IEquatable<BotGameAssistSelectCharReq>, IDeepCloneable<BotGameAssistSelectCharReq>
{
	private static readonly MessageParser<BotGameAssistSelectCharReq> _parser = new MessageParser<BotGameAssistSelectCharReq>(() => new BotGameAssistSelectCharReq());

	private UnknownFieldSet _unknownFields;

	public const int AssistKeyFieldNumber = 2;

	private string AssistKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<BotGameAssistSelectCharReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(4);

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
	public BotGameAssistSelectCharReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameAssistSelectCharReq(BotGameAssistSelectCharReq _1)
		: this()
	{
		AssistKey_ = _1.AssistKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameAssistSelectCharReq Clone()
	{
		return new BotGameAssistSelectCharReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameAssistSelectCharReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameAssistSelectCharReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AssistKey != _1.AssistKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (AssistKey.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(AssistKey);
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
	public void MergeFrom(BotGameAssistSelectCharReq _1)
	{
		if (_1 != null)
		{
			if (_1.AssistKey.Length != 0)
			{
				AssistKey = _1.AssistKey;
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
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				AssistKey = _1.ReadString();
			}
		}
	}
}
