using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendReceivedReputationNtf : IMessage<FriendReceivedReputationNtf>, IMessage, IEquatable<FriendReceivedReputationNtf>, IDeepCloneable<FriendReceivedReputationNtf>
{
	private static readonly MessageParser<FriendReceivedReputationNtf> _parser = new MessageParser<FriendReceivedReputationNtf>(() => new FriendReceivedReputationNtf());

	private UnknownFieldSet _unknownFields;

	public const int GiverUserIdFieldNumber = 1;

	private string GiverUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<FriendReceivedReputationNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string GiverUserId
	{
		get
		{
			return GiverUserId_;
		}
		set
		{
			GiverUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public FriendReceivedReputationNtf()
	{
	}

	[DebuggerNonUserCode]
	public FriendReceivedReputationNtf(FriendReceivedReputationNtf p1)
		: this()
	{
		GiverUserId_ = p1.GiverUserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendReceivedReputationNtf Clone()
	{
		return new FriendReceivedReputationNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendReceivedReputationNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendReceivedReputationNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GiverUserId != p1.GiverUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GiverUserId.Length != 0)
		{
			num ^= GiverUserId.GetHashCode();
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
		if (GiverUserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(GiverUserId);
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
		if (GiverUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GiverUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendReceivedReputationNtf p1)
	{
		if (p1 != null)
		{
			if (p1.GiverUserId.Length != 0)
			{
				GiverUserId = p1.GiverUserId;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				GiverUserId = p1.ReadString();
			}
		}
	}
}
