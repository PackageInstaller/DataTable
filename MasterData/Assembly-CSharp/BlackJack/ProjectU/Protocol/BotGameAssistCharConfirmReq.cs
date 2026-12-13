using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameAssistCharConfirmReq : IMessage<BotGameAssistCharConfirmReq>, IMessage, IEquatable<BotGameAssistCharConfirmReq>, IDeepCloneable<BotGameAssistCharConfirmReq>
{
	private static readonly MessageParser<BotGameAssistCharConfirmReq> _parser = new MessageParser<BotGameAssistCharConfirmReq>(() => new BotGameAssistCharConfirmReq());

	private UnknownFieldSet _unknownFields;

	public const int AssistKeyFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_AssistKey_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> AssistKey_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameAssistCharConfirmReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> AssistKey => AssistKey_;

	[DebuggerNonUserCode]
	public BotGameAssistCharConfirmReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameAssistCharConfirmReq(BotGameAssistCharConfirmReq _1)
		: this()
	{
		AssistKey_ = _1.AssistKey_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameAssistCharConfirmReq Clone()
	{
		return new BotGameAssistCharConfirmReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameAssistCharConfirmReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameAssistCharConfirmReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		num += AssistKey_.CalculateSize(_repeated_AssistKey_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameAssistCharConfirmReq _1)
	{
		if (_1 != null)
		{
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
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				AssistKey_.AddEntriesFrom(_1, _repeated_AssistKey_codec);
			}
		}
	}
}
