using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WordsAuspiciousReceiveWordNtf : IMessage<WordsAuspiciousReceiveWordNtf>, IMessage, IEquatable<WordsAuspiciousReceiveWordNtf>, IDeepCloneable<WordsAuspiciousReceiveWordNtf>
{
	private static readonly MessageParser<WordsAuspiciousReceiveWordNtf> _parser = new MessageParser<WordsAuspiciousReceiveWordNtf>(() => new WordsAuspiciousReceiveWordNtf());

	private UnknownFieldSet _unknownFields;

	public const int ReceiveWordInfoListFieldNumber = 1;

	private static readonly FieldCodec<ProReceiveWordInfo> _repeated_ReceiveWordInfoList_codec = FieldCodec.ForMessage(10u, ProReceiveWordInfo.Parser);

	private readonly RepeatedField<ProReceiveWordInfo> ReceiveWordInfoList_ = new RepeatedField<ProReceiveWordInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<WordsAuspiciousReceiveWordNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(49);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProReceiveWordInfo> ReceiveWordInfoList => ReceiveWordInfoList_;

	[DebuggerNonUserCode]
	public WordsAuspiciousReceiveWordNtf()
	{
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousReceiveWordNtf(WordsAuspiciousReceiveWordNtf p1)
		: this()
	{
		ReceiveWordInfoList_ = p1.ReceiveWordInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousReceiveWordNtf Clone()
	{
		return new WordsAuspiciousReceiveWordNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WordsAuspiciousReceiveWordNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordsAuspiciousReceiveWordNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!ReceiveWordInfoList_.Equals(p1.ReceiveWordInfoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ReceiveWordInfoList_.GetHashCode();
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
		ReceiveWordInfoList_.WriteTo(p1, _repeated_ReceiveWordInfoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ReceiveWordInfoList_.CalculateSize(_repeated_ReceiveWordInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WordsAuspiciousReceiveWordNtf p1)
	{
		if (p1 != null)
		{
			ReceiveWordInfoList_.Add(p1.ReceiveWordInfoList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				ReceiveWordInfoList_.AddEntriesFrom(p1, _repeated_ReceiveWordInfoList_codec);
			}
		}
	}
}
