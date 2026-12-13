using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendInviteAcceptAck : IMessage<FriendInviteAcceptAck>, IMessage, IEquatable<FriendInviteAcceptAck>, IDeepCloneable<FriendInviteAcceptAck>
{
	private static readonly MessageParser<FriendInviteAcceptAck> _parser = new MessageParser<FriendInviteAcceptAck>(() => new FriendInviteAcceptAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ReqFieldNumber = 2;

	private FriendInviteAcceptReq Req_;

	public const int AcceptedUsersFieldNumber = 3;

	private static readonly FieldCodec<ProUserSummary> _repeated_AcceptedUsers_codec = FieldCodec.ForMessage(26u, ProUserSummary.Parser);

	private readonly RepeatedField<ProUserSummary> AcceptedUsers_ = new RepeatedField<ProUserSummary>();

	public const int FailedUserFieldNumber = 4;

	private ProUserSummary FailedUser_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendInviteAcceptAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(6);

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
	public FriendInviteAcceptReq Req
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
	public RepeatedField<ProUserSummary> AcceptedUsers => AcceptedUsers_;

	[DebuggerNonUserCode]
	public ProUserSummary FailedUser
	{
		get
		{
			return FailedUser_;
		}
		set
		{
			FailedUser_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendInviteAcceptAck()
	{
	}

	[DebuggerNonUserCode]
	public FriendInviteAcceptAck(FriendInviteAcceptAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Req_ = ((_1.Req_ != null) ? _1.Req_.Clone() : null);
		AcceptedUsers_ = _1.AcceptedUsers_.Clone();
		FailedUser_ = ((_1.FailedUser_ != null) ? _1.FailedUser_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteAcceptAck Clone()
	{
		return new FriendInviteAcceptAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendInviteAcceptAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteAcceptAck _1)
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
		if (!AcceptedUsers_.Equals(_1.AcceptedUsers_))
		{
			return false;
		}
		if (!object.Equals(FailedUser, _1.FailedUser))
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
		num ^= AcceptedUsers_.GetHashCode();
		if (FailedUser_ != null)
		{
			num ^= FailedUser.GetHashCode();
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
		AcceptedUsers_.WriteTo(_1, _repeated_AcceptedUsers_codec);
		if (FailedUser_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(FailedUser);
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
		num += AcceptedUsers_.CalculateSize(_repeated_AcceptedUsers_codec);
		if (FailedUser_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FailedUser);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendInviteAcceptAck _1)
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
				Req_ = new FriendInviteAcceptReq();
			}
			Req.MergeFrom(_1.Req);
		}
		AcceptedUsers_.Add(_1.AcceptedUsers_);
		if (_1.FailedUser_ != null)
		{
			if (FailedUser_ == null)
			{
				FailedUser_ = new ProUserSummary();
			}
			FailedUser.MergeFrom(_1.FailedUser);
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
					Req_ = new FriendInviteAcceptReq();
				}
				_1.ReadMessage(Req_);
				break;
			case 26u:
				AcceptedUsers_.AddEntriesFrom(_1, _repeated_AcceptedUsers_codec);
				break;
			case 34u:
				if (FailedUser_ == null)
				{
					FailedUser_ = new ProUserSummary();
				}
				_1.ReadMessage(FailedUser_);
				break;
			}
		}
	}
}
