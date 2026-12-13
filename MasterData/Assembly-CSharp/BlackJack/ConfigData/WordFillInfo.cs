using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class WordFillInfo : IMessage<WordFillInfo>, IMessage, IEquatable<WordFillInfo>, IDeepCloneable<WordFillInfo>
{
	private static readonly MessageParser<WordFillInfo> _parser = new MessageParser<WordFillInfo>(() => new WordFillInfo());

	private UnknownFieldSet _unknownFields;

	public const int WordIdFieldNumber = 1;

	private int WordId_;

	public const int WordIndexFieldNumber = 2;

	private int WordIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<WordFillInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(234);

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
	public WordFillInfo()
	{
	}

	[DebuggerNonUserCode]
	public WordFillInfo(WordFillInfo _1)
		: this()
	{
		WordId_ = _1.WordId_;
		WordIndex_ = _1.WordIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordFillInfo Clone()
	{
		return new WordFillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WordFillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordFillInfo _1)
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
		if (WordIndex != _1.WordIndex)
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
		if (WordIndex != 0)
		{
			num ^= WordIndex.GetHashCode();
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
		if (WordIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(WordIndex);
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
		if (WordIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WordFillInfo _1)
	{
		if (_1 != null)
		{
			if (_1.WordId != 0)
			{
				WordId = _1.WordId;
			}
			if (_1.WordIndex != 0)
			{
				WordIndex = _1.WordIndex;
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
				WordId = _1.ReadInt32();
				break;
			case 16u:
				WordIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
