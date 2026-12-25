using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CrosswordSentenceGameFinishAck : IMessage<CrosswordSentenceGameFinishAck>, IMessage, IEquatable<CrosswordSentenceGameFinishAck>, IDeepCloneable<CrosswordSentenceGameFinishAck>
{
	private static readonly MessageParser<CrosswordSentenceGameFinishAck> _parser = new MessageParser<CrosswordSentenceGameFinishAck>(() => new CrosswordSentenceGameFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CrosswordAnswerIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CrosswordAnswerIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CrosswordAnswerIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CrosswordSentenceGameFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CrosswordReflection.Descriptor.MessageTypes.get_Item(1);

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
	public RepeatedField<int> CrosswordAnswerIds => CrosswordAnswerIds_;

	[DebuggerNonUserCode]
	public CrosswordSentenceGameFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public CrosswordSentenceGameFinishAck(CrosswordSentenceGameFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CrosswordAnswerIds_ = p1.CrosswordAnswerIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CrosswordSentenceGameFinishAck Clone()
	{
		return new CrosswordSentenceGameFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CrosswordSentenceGameFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CrosswordSentenceGameFinishAck p1)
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
		if (!CrosswordAnswerIds_.Equals(p1.CrosswordAnswerIds_))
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
		num ^= CrosswordAnswerIds_.GetHashCode();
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
		CrosswordAnswerIds_.WriteTo(p1, _repeated_CrosswordAnswerIds_codec);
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
		num += CrosswordAnswerIds_.CalculateSize(_repeated_CrosswordAnswerIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CrosswordSentenceGameFinishAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			CrosswordAnswerIds_.Add(p1.CrosswordAnswerIds_);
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
			case 18u:
				CrosswordAnswerIds_.AddEntriesFrom(p1, _repeated_CrosswordAnswerIds_codec);
				break;
			}
		}
	}
}
