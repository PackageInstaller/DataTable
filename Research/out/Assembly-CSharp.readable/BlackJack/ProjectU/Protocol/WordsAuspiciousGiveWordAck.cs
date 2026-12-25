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
	public WordsAuspiciousGiveWordAck(WordsAuspiciousGiveWordAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FriendUserId_ = p1.FriendUserId_;
		GiveWordId_ = p1.GiveWordId_;
		GainWordId_ = p1.GainWordId_;
		BagItemList_ = p1.BagItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousGiveWordAck Clone()
	{
		return new WordsAuspiciousGiveWordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WordsAuspiciousGiveWordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordsAuspiciousGiveWordAck p1)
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
		if (FriendUserId != p1.FriendUserId)
		{
			return false;
		}
		if (GiveWordId != p1.GiveWordId)
		{
			return false;
		}
		if (GainWordId != p1.GainWordId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (FriendUserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(FriendUserId);
		}
		if (GiveWordId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GiveWordId);
		}
		if (GainWordId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(GainWordId);
		}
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
	public void MergeFrom(WordsAuspiciousGiveWordAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.FriendUserId.Length != 0)
			{
				FriendUserId = p1.FriendUserId;
			}
			if (p1.GiveWordId != 0)
			{
				GiveWordId = p1.GiveWordId;
			}
			if (p1.GainWordId != 0)
			{
				GainWordId = p1.GainWordId;
			}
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
			case 18u:
				FriendUserId = p1.ReadString();
				break;
			case 24u:
				GiveWordId = p1.ReadInt32();
				break;
			case 32u:
				GainWordId = p1.ReadInt32();
				break;
			case 42u:
				BagItemList_.AddEntriesFrom(p1, _repeated_BagItemList_codec);
				break;
			}
		}
	}
}
