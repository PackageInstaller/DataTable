using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WordsAuspiciousGiveWordReq : IMessage<WordsAuspiciousGiveWordReq>, IMessage, IEquatable<WordsAuspiciousGiveWordReq>, IDeepCloneable<WordsAuspiciousGiveWordReq>
{
	private static readonly MessageParser<WordsAuspiciousGiveWordReq> _parser = new MessageParser<WordsAuspiciousGiveWordReq>(() => new WordsAuspiciousGiveWordReq());

	private UnknownFieldSet _unknownFields;

	public const int FriendUserIdFieldNumber = 1;

	private string FriendUserId_ = "";

	public const int GiveWordIdFieldNumber = 2;

	private int GiveWordId_;

	[DebuggerNonUserCode]
	public static MessageParser<WordsAuspiciousGiveWordReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(47);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public WordsAuspiciousGiveWordReq()
	{
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousGiveWordReq(WordsAuspiciousGiveWordReq _1)
		: this()
	{
		FriendUserId_ = _1.FriendUserId_;
		GiveWordId_ = _1.GiveWordId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousGiveWordReq Clone()
	{
		return new WordsAuspiciousGiveWordReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WordsAuspiciousGiveWordReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordsAuspiciousGiveWordReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (FriendUserId != _1.FriendUserId)
		{
			return false;
		}
		if (GiveWordId != _1.GiveWordId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FriendUserId.Length != 0)
		{
			num ^= FriendUserId.GetHashCode();
		}
		if (GiveWordId != 0)
		{
			num ^= GiveWordId.GetHashCode();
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
		if (FriendUserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(FriendUserId);
		}
		if (GiveWordId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GiveWordId);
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
		if (FriendUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FriendUserId);
		}
		if (GiveWordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiveWordId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WordsAuspiciousGiveWordReq _1)
	{
		if (_1 != null)
		{
			if (_1.FriendUserId.Length != 0)
			{
				FriendUserId = _1.FriendUserId;
			}
			if (_1.GiveWordId != 0)
			{
				GiveWordId = _1.GiveWordId;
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
			case 10u:
				FriendUserId = _1.ReadString();
				break;
			case 16u:
				GiveWordId = _1.ReadInt32();
				break;
			}
		}
	}
}
