using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CrosswordSentenceGameFinishReq : IMessage<CrosswordSentenceGameFinishReq>, IMessage, IEquatable<CrosswordSentenceGameFinishReq>, IDeepCloneable<CrosswordSentenceGameFinishReq>
{
	private static readonly MessageParser<CrosswordSentenceGameFinishReq> _parser = new MessageParser<CrosswordSentenceGameFinishReq>(() => new CrosswordSentenceGameFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int CrosswordAnswerIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_CrosswordAnswerIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> CrosswordAnswerIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CrosswordSentenceGameFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CrosswordReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> CrosswordAnswerIds => CrosswordAnswerIds_;

	[DebuggerNonUserCode]
	public CrosswordSentenceGameFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public CrosswordSentenceGameFinishReq(CrosswordSentenceGameFinishReq _1)
		: this()
	{
		CrosswordAnswerIds_ = _1.CrosswordAnswerIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CrosswordSentenceGameFinishReq Clone()
	{
		return new CrosswordSentenceGameFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CrosswordSentenceGameFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CrosswordSentenceGameFinishReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CrosswordAnswerIds_.Equals(_1.CrosswordAnswerIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream _1)
	{
		CrosswordAnswerIds_.WriteTo(_1, _repeated_CrosswordAnswerIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CrosswordAnswerIds_.CalculateSize(_repeated_CrosswordAnswerIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CrosswordSentenceGameFinishReq _1)
	{
		if (_1 != null)
		{
			CrosswordAnswerIds_.Add(_1.CrosswordAnswerIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				CrosswordAnswerIds_.AddEntriesFrom(_1, _repeated_CrosswordAnswerIds_codec);
			}
		}
	}
}
