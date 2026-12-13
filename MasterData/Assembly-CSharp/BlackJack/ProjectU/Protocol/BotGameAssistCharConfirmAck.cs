using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameAssistCharConfirmAck : IMessage<BotGameAssistCharConfirmAck>, IMessage, IEquatable<BotGameAssistCharConfirmAck>, IDeepCloneable<BotGameAssistCharConfirmAck>
{
	private static readonly MessageParser<BotGameAssistCharConfirmAck> _parser = new MessageParser<BotGameAssistCharConfirmAck>(() => new BotGameAssistCharConfirmAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AssistKeyFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_AssistKey_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> AssistKey_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameAssistCharConfirmAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(9);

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
	public RepeatedField<string> AssistKey => AssistKey_;

	[DebuggerNonUserCode]
	public BotGameAssistCharConfirmAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameAssistCharConfirmAck(BotGameAssistCharConfirmAck _1)
		: this()
	{
		Result_ = _1.Result_;
		AssistKey_ = _1.AssistKey_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameAssistCharConfirmAck Clone()
	{
		return new BotGameAssistCharConfirmAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameAssistCharConfirmAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameAssistCharConfirmAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!AssistKey_.Equals(_1.AssistKey_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= AssistKey_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		AssistKey_.WriteTo(_1, _repeated_AssistKey_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		num += AssistKey_.CalculateSize(_repeated_AssistKey_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameAssistCharConfirmAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			AssistKey_.Add(_1.AssistKey_);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				AssistKey_.AddEntriesFrom(_1, _repeated_AssistKey_codec);
				break;
			}
		}
	}
}
