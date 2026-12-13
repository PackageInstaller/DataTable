using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WordsAuspiciousGiveWordAck : IMessage<WordsAuspiciousGiveWordAck>, IMessage, IEquatable<WordsAuspiciousGiveWordAck>, IDeepCloneable<WordsAuspiciousGiveWordAck>
{
	private static readonly MessageParser<WordsAuspiciousGiveWordAck> _parser = new MessageParser<WordsAuspiciousGiveWordAck>(() => new WordsAuspiciousGiveWordAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FriendUserIdFieldNumber = 2;

	private string FriendUserId_ = "";

	public const int GiveWordIdFieldNumber = 3;

	private int GiveWordId_;

	public const int GainWordIdFieldNumber = 4;

	private int GainWordId_;

	public const int BagItemListFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BagItemList_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BagItemList_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<WordsAuspiciousGiveWordAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(48);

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
	public string FriendUserId
	{
		get
		{
			return FriendUserId_;
		}
		set
		{
			FriendUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int GiveWordId
	{
		get
		{
			return GiveWordId_;
		}
		set
		{
			GiveWordId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GainWordId
	{
		get
		{
			return GainWordId_;
		}
		set
		{
			GainWordId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BagItemList => BagItemList_;

	[DebuggerNonUserCode]
	public WordsAuspiciousGiveWordAck()
	{
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousGiveWordAck(WordsAuspiciousGiveWordAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FriendUserId_ = _1.FriendUserId_;
		GiveWordId_ = _1.GiveWordId_;
		GainWordId_ = _1.GainWordId_;
		BagItemList_ = _1.BagItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousGiveWordAck Clone()
	{
		return new WordsAuspiciousGiveWordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WordsAuspiciousGiveWordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordsAuspiciousGiveWordAck _1)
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
		if (FriendUserId != _1.FriendUserId)
		{
			return false;
		}
		if (GiveWordId != _1.GiveWordId)
		{
			return false;
		}
		if (GainWordId != _1.GainWordId)
		{
			return false;
		}
		if (!BagItemList_.Equals(_1.BagItemList_))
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
		if (FriendUserId.Length != 0)
		{
			num ^= FriendUserId.GetHashCode();
		}
		if (GiveWordId != 0)
		{
			num ^= GiveWordId.GetHashCode();
		}
		if (GainWordId != 0)
		{
			num ^= GainWordId.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (FriendUserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(FriendUserId);
		}
		if (GiveWordId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GiveWordId);
		}
		if (GainWordId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GainWordId);
		}
		BagItemList_.WriteTo(_1, _repeated_BagItemList_codec);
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
		if (FriendUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FriendUserId);
		}
		if (GiveWordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiveWordId);
		}
		if (GainWordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GainWordId);
		}
		num += BagItemList_.CalculateSize(_repeated_BagItemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WordsAuspiciousGiveWordAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.FriendUserId.Length != 0)
			{
				FriendUserId = _1.FriendUserId;
			}
			if (_1.GiveWordId != 0)
			{
				GiveWordId = _1.GiveWordId;
			}
			if (_1.GainWordId != 0)
			{
				GainWordId = _1.GainWordId;
			}
			BagItemList_.Add(_1.BagItemList_);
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
			case 18u:
				FriendUserId = _1.ReadString();
				break;
			case 24u:
				GiveWordId = _1.ReadInt32();
				break;
			case 32u:
				GainWordId = _1.ReadInt32();
				break;
			case 42u:
				BagItemList_.AddEntriesFrom(_1, _repeated_BagItemList_codec);
				break;
			}
		}
	}
}
