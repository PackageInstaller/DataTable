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
	public BotGameAssistRemoveCharAck(BotGameAssistRemoveCharAck p1)
		: this()
	{
		Result_ = p1.Result_;
		AssistKeys_ = p1.AssistKeys_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameAssistRemoveCharAck Clone()
	{
		return new BotGameAssistRemoveCharAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameAssistRemoveCharAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameAssistRemoveCharAck p1)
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
		if (!AssistKeys_.Equals(p1.AssistKeys_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		AssistKeys_.WriteTo(p1, _repeated_AssistKeys_codec);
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
		num += AssistKeys_.CalculateSize(_repeated_AssistKeys_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameAssistRemoveCharAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			AssistKeys_.Add(p1.AssistKeys_);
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
				AssistKeys_.AddEntriesFrom(p1, _repeated_AssistKeys_codec);
				break;
			}
		}
	}
}
