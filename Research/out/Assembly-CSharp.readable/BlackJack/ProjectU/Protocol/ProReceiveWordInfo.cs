using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProReceiveWordInfo : IMessage<ProReceiveWordInfo>, IMessage, IEquatable<ProReceiveWordInfo>, IDeepCloneable<ProReceiveWordInfo>
{
	private static readonly MessageParser<ProReceiveWordInfo> _parser = new MessageParser<ProReceiveWordInfo>(() => new ProReceiveWordInfo());

	private UnknownFieldSet _unknownFields;

	public const int ReceiveWordSourceFieldNumber = 1;

	private int ReceiveWordSource_;

	public const int FriendUserIdFieldNumber = 2;

	private string FriendUserId_ = "";

	public const int WordIdFieldNumber = 3;

	private int WordId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProReceiveWordInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(226);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ReceiveWordSource
	{
		get
		{
			return ReceiveWordSource_;
		}
		set
		{
			ReceiveWordSource_ = value;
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
	public ProReceiveWordInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProReceiveWordInfo(ProReceiveWordInfo p1)
		: this()
	{
		ReceiveWordSource_ = p1.ReceiveWordSource_;
		FriendUserId_ = p1.FriendUserId_;
		WordId_ = p1.WordId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProReceiveWordInfo Clone()
	{
		return new ProReceiveWordInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProReceiveWordInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProReceiveWordInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ReceiveWordSource != p1.ReceiveWordSource)
		{
			return false;
		}
		if (FriendUserId != p1.FriendUserId)
		{
			return false;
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
		if (ReceiveWordSource != 0)
		{
			num ^= ReceiveWordSource.GetHashCode();
		}
		if (FriendUserId.Length != 0)
		{
			num ^= FriendUserId.GetHashCode();
		}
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
		if (ReceiveWordSource != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ReceiveWordSource);
		}
		if (FriendUserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(FriendUserId);
		}
		if (WordId != 0)
		{
			p1.WriteRawTag(24);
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
		if (ReceiveWordSource != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReceiveWordSource);
		}
		if (FriendUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FriendUserId);
		}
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
	public void MergeFrom(ProReceiveWordInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ReceiveWordSource != 0)
			{
				ReceiveWordSource = p1.ReceiveWordSource;
			}
			if (p1.FriendUserId.Length != 0)
			{
				FriendUserId = p1.FriendUserId;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				ReceiveWordSource = p1.ReadInt32();
				break;
			case 18u:
				FriendUserId = p1.ReadString();
				break;
			case 24u:
				WordId = p1.ReadInt32();
				break;
			}
		}
	}
}
