using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendFindReq : IMessage<FriendFindReq>, IMessage, IEquatable<FriendFindReq>, IDeepCloneable<FriendFindReq>
{
	private static readonly MessageParser<FriendFindReq> _parser = new MessageParser<FriendFindReq>(() => new FriendFindReq());

	private UnknownFieldSet _unknownFields;

	public const int TargetBornChannelIdFieldNumber = 1;

	private int TargetBornChannelId_;

	public const int PartialNameFieldNumber = 2;

	private string PartialName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<FriendFindReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TargetBornChannelId
	{
		get
		{
			return TargetBornChannelId_;
		}
		set
		{
			TargetBornChannelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PartialName
	{
		get
		{
			return PartialName_;
		}
		set
		{
			PartialName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public FriendFindReq()
	{
	}

	[DebuggerNonUserCode]
	public FriendFindReq(FriendFindReq p1)
		: this()
	{
		TargetBornChannelId_ = p1.TargetBornChannelId_;
		PartialName_ = p1.PartialName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendFindReq Clone()
	{
		return new FriendFindReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendFindReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendFindReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TargetBornChannelId != p1.TargetBornChannelId)
		{
			return false;
		}
		if (PartialName != p1.PartialName)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TargetBornChannelId != 0)
		{
			num ^= TargetBornChannelId.GetHashCode();
		}
		if (PartialName.Length != 0)
		{
			num ^= PartialName.GetHashCode();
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
		if (TargetBornChannelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TargetBornChannelId);
		}
		if (PartialName.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(PartialName);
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
		if (TargetBornChannelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetBornChannelId);
		}
		if (PartialName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PartialName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendFindReq p1)
	{
		if (p1 != null)
		{
			if (p1.TargetBornChannelId != 0)
			{
				TargetBornChannelId = p1.TargetBornChannelId;
			}
			if (p1.PartialName.Length != 0)
			{
				PartialName = p1.PartialName;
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
				TargetBornChannelId = p1.ReadInt32();
				break;
			case 18u:
				PartialName = p1.ReadString();
				break;
			}
		}
	}
}
