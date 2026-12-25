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
	public WordsAuspiciousGiveWordReq(WordsAuspiciousGiveWordReq p1)
		: this()
	{
		FriendUserId_ = p1.FriendUserId_;
		GiveWordId_ = p1.GiveWordId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WordsAuspiciousGiveWordReq Clone()
	{
		return new WordsAuspiciousGiveWordReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WordsAuspiciousGiveWordReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(WordsAuspiciousGiveWordReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (FriendUserId != p1.FriendUserId)
		{
			return false;
		}
		if (GiveWordId != p1.GiveWordId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (FriendUserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(FriendUserId);
		}
		if (GiveWordId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GiveWordId);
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
	public void MergeFrom(WordsAuspiciousGiveWordReq p1)
	{
		if (p1 != null)
		{
			if (p1.FriendUserId.Length != 0)
			{
				FriendUserId = p1.FriendUserId;
			}
			if (p1.GiveWordId != 0)
			{
				GiveWordId = p1.GiveWordId;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 10u:
				FriendUserId = p1.ReadString();
				break;
			case 16u:
				GiveWordId = p1.ReadInt32();
				break;
			}
		}
	}
}
