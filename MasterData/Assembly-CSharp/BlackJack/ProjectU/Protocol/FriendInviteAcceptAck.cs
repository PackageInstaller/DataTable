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
	public FriendInviteAcceptAck(FriendInviteAcceptAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Req_ = ((p1.Req_ != null) ? p1.Req_.Clone() : null);
		AcceptedUsers_ = p1.AcceptedUsers_.Clone();
		FailedUser_ = ((p1.FailedUser_ != null) ? p1.FailedUser_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteAcceptAck Clone()
	{
		return new FriendInviteAcceptAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendInviteAcceptAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteAcceptAck p1)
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
		if (!AcceptedUsers_.Equals(p1.AcceptedUsers_))
		{
			return false;
		}
		if (!object.Equals(FailedUser, p1.FailedUser))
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
		AcceptedUsers_.WriteTo(p1, _repeated_AcceptedUsers_codec);
		if (FailedUser_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(FailedUser);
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
	public void MergeFrom(FriendInviteAcceptAck p1)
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
				Req_ = new FriendInviteAcceptReq();
			}
			Req.MergeFrom(p1.Req);
		}
		AcceptedUsers_.Add(p1.AcceptedUsers_);
		if (p1.FailedUser_ != null)
		{
			if (FailedUser_ == null)
			{
				FailedUser_ = new ProUserSummary();
			}
			FailedUser.MergeFrom(p1.FailedUser);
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
					Req_ = new FriendInviteAcceptReq();
				}
				p1.ReadMessage(Req_);
				break;
			case 26u:
				AcceptedUsers_.AddEntriesFrom(p1, _repeated_AcceptedUsers_codec);
				break;
			case 34u:
				if (FailedUser_ == null)
				{
					FailedUser_ = new ProUserSummary();
				}
				p1.ReadMessage(FailedUser_);
				break;
			}
		}
	}
}
