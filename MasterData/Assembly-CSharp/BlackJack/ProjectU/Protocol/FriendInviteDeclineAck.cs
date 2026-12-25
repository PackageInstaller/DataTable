using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendInviteDeclineAck : IMessage<FriendInviteDeclineAck>, IMessage, IEquatable<FriendInviteDeclineAck>, IDeepCloneable<FriendInviteDeclineAck>
{
	private static readonly MessageParser<FriendInviteDeclineAck> _parser = new MessageParser<FriendInviteDeclineAck>(() => new FriendInviteDeclineAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ReqFieldNumber = 2;

	private FriendInviteDeclineReq Req_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendInviteDeclineAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(9);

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
	public FriendInviteDeclineReq Req
	{
		get
		{
			return Req_;
		}
		set
		{
			Req_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendInviteDeclineAck()
	{
	}

	[DebuggerNonUserCode]
	public FriendInviteDeclineAck(FriendInviteDeclineAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Req_ = ((p1.Req_ != null) ? p1.Req_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteDeclineAck Clone()
	{
		return new FriendInviteDeclineAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendInviteDeclineAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteDeclineAck p1)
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
		if (!object.Equals(Req, p1.Req))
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
		if (Req_ != null)
		{
			num ^= Req.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Req_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(Req);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (Req_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Req);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendInviteDeclineAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.Req_ != null)
		{
			if (Req_ == null)
			{
				Req_ = new FriendInviteDeclineReq();
			}
			Req.MergeFrom(p1.Req);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				if (Req_ == null)
				{
					Req_ = new FriendInviteDeclineReq();
				}
				p1.ReadMessage(Req_);
				break;
			}
		}
	}
}
