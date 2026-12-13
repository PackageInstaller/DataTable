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
	public FriendFindReq(FriendFindReq _1)
		: this()
	{
		TargetBornChannelId_ = _1.TargetBornChannelId_;
		PartialName_ = _1.PartialName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendFindReq Clone()
	{
		return new FriendFindReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendFindReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendFindReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TargetBornChannelId != _1.TargetBornChannelId)
		{
			return false;
		}
		if (PartialName != _1.PartialName)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TargetBornChannelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TargetBornChannelId);
		}
		if (PartialName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(PartialName);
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
	public void MergeFrom(FriendFindReq _1)
	{
		if (_1 != null)
		{
			if (_1.TargetBornChannelId != 0)
			{
				TargetBornChannelId = _1.TargetBornChannelId;
			}
			if (_1.PartialName.Length != 0)
			{
				PartialName = _1.PartialName;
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
			case 8u:
				TargetBornChannelId = _1.ReadInt32();
				break;
			case 18u:
				PartialName = _1.ReadString();
				break;
			}
		}
	}
}
