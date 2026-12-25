using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WordsAuspiciousConfirmWordAck : IMessage<WordsAuspiciousConfirmWordAck>, IMessage, IEquatable<WordsAuspiciousConfirmWordAck>, IDeepCloneable<WordsAuspiciousConfirmWordAck>
{
	private static readonly MessageParser<WordsAuspiciousConfirmWordAck> _parser = new MessageParser<WordsAuspiciousConfirmWordAck>(() => new WordsAuspiciousConfirmWordAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int WordIdListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_WordIdList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> WordIdList_ = new RepeatedField<int>();

	public const int BagItemListFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BagItemList_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BagItemList_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<WordsAuspiciousConfirmWordAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(51);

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
	public RepeatedField<int> WordIdList => WordIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BagItemList => BagItemList_;

	[DebuggerNonUserCode]
	public WordsAuspiciousConfirmWordAck()
	{
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousConfirmWordAck(WordsAuspiciousConfirmWordAck p1)
		: this()
	{
		Result_ = p1.Result_;
		WordIdList_ = p1.WordIdList_.Clone();
		BagItemList_ = p1.BagItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousConfirmWordAck Clone()
	{
		return new WordsAuspiciousConfirmWordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WordsAuspiciousConfirmWordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordsAuspiciousConfirmWordAck p1)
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
		if (!WordIdList_.Equals(p1.WordIdList_))
		{
			return false;
		}
		if (!BagItemList_.Equals(p1.BagItemList_))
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
		num ^= WordIdList_.GetHashCode();
		num ^= BagItemList_.GetHashCode();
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
		WordIdList_.WriteTo(p1, _repeated_WordIdList_codec);
		BagItemList_.WriteTo(p1, _repeated_BagItemList_codec);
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
		num += WordIdList_.CalculateSize(_repeated_WordIdList_codec);
		num += BagItemList_.CalculateSize(_repeated_BagItemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WordsAuspiciousConfirmWordAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			WordIdList_.Add(p1.WordIdList_);
			BagItemList_.Add(p1.BagItemList_);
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
				WordIdList_.AddEntriesFrom(p1, _repeated_WordIdList_codec);
				break;
			case 26u:
				BagItemList_.AddEntriesFrom(p1, _repeated_BagItemList_codec);
				break;
			}
		}
	}
}
