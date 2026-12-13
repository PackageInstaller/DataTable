using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WordsAuspiciousFillWordAck : IMessage<WordsAuspiciousFillWordAck>, IMessage, IEquatable<WordsAuspiciousFillWordAck>, IDeepCloneable<WordsAuspiciousFillWordAck>
{
	private static readonly MessageParser<WordsAuspiciousFillWordAck> _parser = new MessageParser<WordsAuspiciousFillWordAck>(() => new WordsAuspiciousFillWordAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CoupletsScrollTypeFieldNumber = 2;

	private int CoupletsScrollType_;

	public const int WordIndexFieldNumber = 3;

	private int WordIndex_;

	public const int WordIdFieldNumber = 4;

	private int WordId_;

	[DebuggerNonUserCode]
	public static MessageParser<WordsAuspiciousFillWordAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(40);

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
	public int CoupletsScrollType
	{
		get
		{
			return CoupletsScrollType_;
		}
		set
		{
			CoupletsScrollType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WordIndex
	{
		get
		{
			return WordIndex_;
		}
		set
		{
			WordIndex_ = value;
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
	public WordsAuspiciousFillWordAck()
	{
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousFillWordAck(WordsAuspiciousFillWordAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CoupletsScrollType_ = _1.CoupletsScrollType_;
		WordIndex_ = _1.WordIndex_;
		WordId_ = _1.WordId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousFillWordAck Clone()
	{
		return new WordsAuspiciousFillWordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WordsAuspiciousFillWordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordsAuspiciousFillWordAck _1)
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
		if (CoupletsScrollType != _1.CoupletsScrollType)
		{
			return false;
		}
		if (WordIndex != _1.WordIndex)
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
		if (CoupletsScrollType != 0)
		{
			num ^= CoupletsScrollType.GetHashCode();
		}
		if (WordIndex != 0)
		{
			num ^= WordIndex.GetHashCode();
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
		if (CoupletsScrollType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CoupletsScrollType);
		}
		if (WordIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(WordIndex);
		}
		if (WordId != 0)
		{
			_1.WriteRawTag(32);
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
		if (CoupletsScrollType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CoupletsScrollType);
		}
		if (WordIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordIndex);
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
	public void MergeFrom(WordsAuspiciousFillWordAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CoupletsScrollType != 0)
			{
				CoupletsScrollType = _1.CoupletsScrollType;
			}
			if (_1.WordIndex != 0)
			{
				WordIndex = _1.WordIndex;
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
				CoupletsScrollType = _1.ReadInt32();
				break;
			case 24u:
				WordIndex = _1.ReadInt32();
				break;
			case 32u:
				WordId = _1.ReadInt32();
				break;
			}
		}
	}
}
