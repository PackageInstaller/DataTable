using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WordsAuspiciousSetAskWordAck : IMessage<WordsAuspiciousSetAskWordAck>, IMessage, IEquatable<WordsAuspiciousSetAskWordAck>, IDeepCloneable<WordsAuspiciousSetAskWordAck>
{
	private static readonly MessageParser<WordsAuspiciousSetAskWordAck> _parser = new MessageParser<WordsAuspiciousSetAskWordAck>(() => new WordsAuspiciousSetAskWordAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int WordIdFieldNumber = 2;

	private int WordId_;

	[DebuggerNonUserCode]
	public static MessageParser<WordsAuspiciousSetAskWordAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(44);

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
	public int WordId
	{
		get
		{
			return WordId_;
		}
		set
		{
			WordId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousSetAskWordAck()
	{
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousSetAskWordAck(WordsAuspiciousSetAskWordAck _1)
		: this()
	{
		Result_ = _1.Result_;
		WordId_ = _1.WordId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousSetAskWordAck Clone()
	{
		return new WordsAuspiciousSetAskWordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WordsAuspiciousSetAskWordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordsAuspiciousSetAskWordAck _1)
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
		if (WordId != _1.WordId)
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
		if (WordId != 0)
		{
			num ^= WordId.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (WordId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(WordId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (WordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WordsAuspiciousSetAskWordAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.WordId != 0)
			{
				WordId = _1.WordId;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				WordId = _1.ReadInt32();
				break;
			}
		}
	}
}
