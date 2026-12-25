using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameAssistCharQueryAck : IMessage<BotGameAssistCharQueryAck>, IMessage, IEquatable<BotGameAssistCharQueryAck>, IDeepCloneable<BotGameAssistCharQueryAck>
{
	private static readonly MessageParser<BotGameAssistCharQueryAck> _parser = new MessageParser<BotGameAssistCharQueryAck>(() => new BotGameAssistCharQueryAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AssistKeyFieldNumber = 2;

	private string AssistKey_ = "";

	public const int CharInfoFieldNumber = 3;

	private ProCharInstanceInfo CharInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameAssistCharQueryAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(11);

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
	public ProCharInstanceInfo CharInfo
	{
		get
		{
			return CharInfo_;
		}
		set
		{
			CharInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameAssistCharQueryAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameAssistCharQueryAck(BotGameAssistCharQueryAck p1)
		: this()
	{
		Result_ = p1.Result_;
		AssistKey_ = p1.AssistKey_;
		CharInfo_ = ((p1.CharInfo_ != null) ? p1.CharInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameAssistCharQueryAck Clone()
	{
		return new BotGameAssistCharQueryAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameAssistCharQueryAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameAssistCharQueryAck p1)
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
		if (AssistKey != p1.AssistKey)
		{
			return false;
		}
		if (!object.Equals(CharInfo, p1.CharInfo))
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
		if (AssistKey.Length != 0)
		{
			num ^= AssistKey.GetHashCode();
		}
		if (CharInfo_ != null)
		{
			num ^= CharInfo.GetHashCode();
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
		if (AssistKey.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(AssistKey);
		}
		if (CharInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(CharInfo);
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
		if (AssistKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AssistKey);
		}
		if (CharInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameAssistCharQueryAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.AssistKey.Length != 0)
		{
			AssistKey = p1.AssistKey;
		}
		if (p1.CharInfo_ != null)
		{
			if (CharInfo_ == null)
			{
				CharInfo_ = new ProCharInstanceInfo();
			}
			CharInfo.MergeFrom(p1.CharInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 18u:
				AssistKey = p1.ReadString();
				break;
			case 26u:
				if (CharInfo_ == null)
				{
					CharInfo_ = new ProCharInstanceInfo();
				}
				p1.ReadMessage(CharInfo_);
				break;
			}
		}
	}
}
