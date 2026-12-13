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
	public FriendReceivedReputationNtf(FriendReceivedReputationNtf _1)
		: this()
	{
		GiverUserId_ = _1.GiverUserId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendReceivedReputationNtf Clone()
	{
		return new FriendReceivedReputationNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendReceivedReputationNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendReceivedReputationNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GiverUserId != _1.GiverUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GiverUserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(GiverUserId);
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
	public void MergeFrom(FriendReceivedReputationNtf _1)
	{
		if (_1 != null)
		{
			if (_1.GiverUserId.Length != 0)
			{
				GiverUserId = _1.GiverUserId;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				GiverUserId = _1.ReadString();
			}
		}
	}
}
