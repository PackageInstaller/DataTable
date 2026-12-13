using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameAssistRemoveCharAck : IMessage<BotGameAssistRemoveCharAck>, IMessage, IEquatable<BotGameAssistRemoveCharAck>, IDeepCloneable<BotGameAssistRemoveCharAck>
{
	private static readonly MessageParser<BotGameAssistRemoveCharAck> _parser = new MessageParser<BotGameAssistRemoveCharAck>(() => new BotGameAssistRemoveCharAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AssistKeysFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_AssistKeys_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> AssistKeys_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameAssistRemoveCharAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(7);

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
	public RepeatedField<string> AssistKeys => AssistKeys_;

	[DebuggerNonUserCode]
	public BotGameAssistRemoveCharAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameAssistRemoveCharAck(BotGameAssistRemoveCharAck _1)
		: this()
	{
		Result_ = _1.Result_;
		AssistKeys_ = _1.AssistKeys_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameAssistRemoveCharAck Clone()
	{
		return new BotGameAssistRemoveCharAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameAssistRemoveCharAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameAssistRemoveCharAck _1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += AssistKeys_.CalculateSize(_repeated_AssistKeys_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameAssistRemoveCharAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 18u:
				AssistKeys_.AddEntriesFrom(_1, _repeated_AssistKeys_codec);
				break;
			}
		}
	}
}
