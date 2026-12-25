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
	public BotGameAssistCharConfirmAck(BotGameAssistCharConfirmAck p1)
		: this()
	{
		Result_ = p1.Result_;
		AssistKey_ = p1.AssistKey_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameAssistCharConfirmAck Clone()
	{
		return new BotGameAssistCharConfirmAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameAssistCharConfirmAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameAssistCharConfirmAck p1)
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
		if (!AssistKey_.Equals(p1.AssistKey_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		AssistKey_.WriteTo(p1, _repeated_AssistKey_codec);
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
		num += AssistKey_.CalculateSize(_repeated_AssistKey_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameAssistCharConfirmAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			AssistKey_.Add(p1.AssistKey_);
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
			case 18u:
				AssistKey_.AddEntriesFrom(p1, _repeated_AssistKey_codec);
				break;
			}
		}
	}
}
