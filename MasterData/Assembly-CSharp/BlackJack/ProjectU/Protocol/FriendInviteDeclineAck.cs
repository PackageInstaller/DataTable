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
	public FriendInviteDeclineAck(FriendInviteDeclineAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Req_ = ((_1.Req_ != null) ? _1.Req_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteDeclineAck Clone()
	{
		return new FriendInviteDeclineAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendInviteDeclineAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteDeclineAck _1)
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
		if (!object.Equals(Req, _1.Req))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (Req_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Req);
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
	public void MergeFrom(FriendInviteDeclineAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.Req_ != null)
		{
			if (Req_ == null)
			{
				Req_ = new FriendInviteDeclineReq();
			}
			Req.MergeFrom(_1.Req);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				if (Req_ == null)
				{
					Req_ = new FriendInviteDeclineReq();
				}
				_1.ReadMessage(Req_);
				break;
			}
		}
	}
}
