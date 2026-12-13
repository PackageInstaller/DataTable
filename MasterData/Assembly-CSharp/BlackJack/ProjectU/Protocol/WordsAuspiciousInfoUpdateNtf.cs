using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WordsAuspiciousInfoUpdateNtf : IMessage<WordsAuspiciousInfoUpdateNtf>, IMessage, IEquatable<WordsAuspiciousInfoUpdateNtf>, IDeepCloneable<WordsAuspiciousInfoUpdateNtf>
{
	private static readonly MessageParser<WordsAuspiciousInfoUpdateNtf> _parser = new MessageParser<WordsAuspiciousInfoUpdateNtf>(() => new WordsAuspiciousInfoUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int AskWordIdFieldNumber = 1;

	private int AskWordId_;

	public const int ReceiveWordInfoListFieldNumber = 2;

	private static readonly FieldCodec<ProReceiveWordInfo> _repeated_ReceiveWordInfoList_codec = FieldCodec.ForMessage(18u, ProReceiveWordInfo.Parser);

	private readonly RepeatedField<ProReceiveWordInfo> ReceiveWordInfoList_ = new RepeatedField<ProReceiveWordInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<WordsAuspiciousInfoUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AskWordId
	{
		get
		{
			return AskWordId_;
		}
		set
		{
			AskWordId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProReceiveWordInfo> ReceiveWordInfoList => ReceiveWordInfoList_;

	[DebuggerNonUserCode]
	public WordsAuspiciousInfoUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousInfoUpdateNtf(WordsAuspiciousInfoUpdateNtf _1)
		: this()
	{
		AskWordId_ = _1.AskWordId_;
		ReceiveWordInfoList_ = _1.ReceiveWordInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousInfoUpdateNtf Clone()
	{
		return new WordsAuspiciousInfoUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WordsAuspiciousInfoUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordsAuspiciousInfoUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AskWordId != _1.AskWordId)
		{
			return false;
		}
		if (!ReceiveWordInfoList_.Equals(_1.ReceiveWordInfoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AskWordId != 0)
		{
			num ^= AskWordId.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (AskWordId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AskWordId);
		}
		ReceiveWordInfoList_.WriteTo(_1, _repeated_ReceiveWordInfoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AskWordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AskWordId);
		}
		num += ReceiveWordInfoList_.CalculateSize(_repeated_ReceiveWordInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WordsAuspiciousInfoUpdateNtf _1)
	{
		if (_1 != null)
		{
			if (_1.AskWordId != 0)
			{
				AskWordId = _1.AskWordId;
			}
			ReceiveWordInfoList_.Add(_1.ReceiveWordInfoList_);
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
				AskWordId = _1.ReadInt32();
				break;
			case 18u:
				ReceiveWordInfoList_.AddEntriesFrom(_1, _repeated_ReceiveWordInfoList_codec);
				break;
			}
		}
	}
}
