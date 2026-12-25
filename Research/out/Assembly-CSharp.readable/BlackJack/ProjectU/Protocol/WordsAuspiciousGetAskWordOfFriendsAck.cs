using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WordsAuspiciousGetAskWordOfFriendsAck : IMessage<WordsAuspiciousGetAskWordOfFriendsAck>, IMessage, IEquatable<WordsAuspiciousGetAskWordOfFriendsAck>, IDeepCloneable<WordsAuspiciousGetAskWordOfFriendsAck>
{
	private static readonly MessageParser<WordsAuspiciousGetAskWordOfFriendsAck> _parser = new MessageParser<WordsAuspiciousGetAskWordOfFriendsAck>(() => new WordsAuspiciousGetAskWordOfFriendsAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AskWordInfoListFieldNumber = 2;

	private static readonly FieldCodec<ProAskWordInfo> _repeated_AskWordInfoList_codec = FieldCodec.ForMessage(18u, ProAskWordInfo.Parser);

	private readonly RepeatedField<ProAskWordInfo> AskWordInfoList_ = new RepeatedField<ProAskWordInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<WordsAuspiciousGetAskWordOfFriendsAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(46);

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
	public RepeatedField<ProAskWordInfo> AskWordInfoList => AskWordInfoList_;

	[DebuggerNonUserCode]
	public WordsAuspiciousGetAskWordOfFriendsAck()
	{
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousGetAskWordOfFriendsAck(WordsAuspiciousGetAskWordOfFriendsAck p1)
		: this()
	{
		Result_ = p1.Result_;
		AskWordInfoList_ = p1.AskWordInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousGetAskWordOfFriendsAck Clone()
	{
		return new WordsAuspiciousGetAskWordOfFriendsAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WordsAuspiciousGetAskWordOfFriendsAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordsAuspiciousGetAskWordOfFriendsAck p1)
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
		if (!AskWordInfoList_.Equals(p1.AskWordInfoList_))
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
		num ^= AskWordInfoList_.GetHashCode();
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
		AskWordInfoList_.WriteTo(p1, _repeated_AskWordInfoList_codec);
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
		num += AskWordInfoList_.CalculateSize(_repeated_AskWordInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WordsAuspiciousGetAskWordOfFriendsAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			AskWordInfoList_.Add(p1.AskWordInfoList_);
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
				AskWordInfoList_.AddEntriesFrom(p1, _repeated_AskWordInfoList_codec);
				break;
			}
		}
	}
}
