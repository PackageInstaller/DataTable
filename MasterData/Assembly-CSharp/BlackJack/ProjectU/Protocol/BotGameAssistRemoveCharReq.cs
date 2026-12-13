using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameAssistRemoveCharReq : IMessage<BotGameAssistRemoveCharReq>, IMessage, IEquatable<BotGameAssistRemoveCharReq>, IDeepCloneable<BotGameAssistRemoveCharReq>
{
	private static readonly MessageParser<BotGameAssistRemoveCharReq> _parser = new MessageParser<BotGameAssistRemoveCharReq>(() => new BotGameAssistRemoveCharReq());

	private UnknownFieldSet _unknownFields;

	public const int AssistKeysFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_AssistKeys_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> AssistKeys_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameAssistRemoveCharReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> AssistKeys => AssistKeys_;

	[DebuggerNonUserCode]
	public BotGameAssistRemoveCharReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameAssistRemoveCharReq(BotGameAssistRemoveCharReq _1)
		: this()
	{
		AssistKeys_ = _1.AssistKeys_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameAssistRemoveCharReq Clone()
	{
		return new BotGameAssistRemoveCharReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameAssistRemoveCharReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameAssistRemoveCharReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!AssistKeys_.Equals(_1.AssistKeys_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AssistKeys_.GetHashCode();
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
		AssistKeys_.WriteTo(_1, _repeated_AssistKeys_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += AssistKeys_.CalculateSize(_repeated_AssistKeys_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameAssistRemoveCharReq _1)
	{
		if (_1 != null)
		{
			AssistKeys_.Add(_1.AssistKeys_);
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
				AssistKeys_.AddEntriesFrom(_1, _repeated_AssistKeys_codec);
			}
		}
	}
}
