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
	public WordsAuspiciousSetAskWordReq(WordsAuspiciousSetAskWordReq p1)
		: this()
	{
		WordId_ = p1.WordId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousSetAskWordReq Clone()
	{
		return new WordsAuspiciousSetAskWordReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WordsAuspiciousSetAskWordReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordsAuspiciousSetAskWordReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (WordId != p1.WordId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (WordId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(WordId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(WordsAuspiciousSetAskWordReq p1)
	{
		if (p1 != null)
		{
			if (p1.WordId != 0)
			{
				WordId = p1.WordId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				WordId = p1.ReadInt32();
			}
		}
	}
}
