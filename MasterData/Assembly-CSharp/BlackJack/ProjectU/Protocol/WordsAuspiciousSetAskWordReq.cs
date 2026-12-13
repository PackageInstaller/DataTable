using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WordsAuspiciousSetAskWordReq : IMessage<WordsAuspiciousSetAskWordReq>, IMessage, IEquatable<WordsAuspiciousSetAskWordReq>, IDeepCloneable<WordsAuspiciousSetAskWordReq>
{
	private static readonly MessageParser<WordsAuspiciousSetAskWordReq> _parser = new MessageParser<WordsAuspiciousSetAskWordReq>(() => new WordsAuspiciousSetAskWordReq());

	private UnknownFieldSet _unknownFields;

	public const int WordIdFieldNumber = 1;

	private int WordId_;

	[DebuggerNonUserCode]
	public static MessageParser<WordsAuspiciousSetAskWordReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public WordsAuspiciousSetAskWordReq()
	{
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousSetAskWordReq(WordsAuspiciousSetAskWordReq _1)
		: this()
	{
		WordId_ = _1.WordId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousSetAskWordReq Clone()
	{
		return new WordsAuspiciousSetAskWordReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WordsAuspiciousSetAskWordReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordsAuspiciousSetAskWordReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (WordId != 0)
		{
			_1.WriteRawTag(8);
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
	public void MergeFrom(WordsAuspiciousSetAskWordReq _1)
	{
		if (_1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				WordId = _1.ReadInt32();
			}
		}
	}
}
