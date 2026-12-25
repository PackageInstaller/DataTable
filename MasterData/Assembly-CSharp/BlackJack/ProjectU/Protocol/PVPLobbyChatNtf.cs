using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyChatNtf : IMessage<PVPLobbyChatNtf>, IMessage, IEquatable<PVPLobbyChatNtf>, IDeepCloneable<PVPLobbyChatNtf>
{
	private static readonly MessageParser<PVPLobbyChatNtf> _parser = new MessageParser<PVPLobbyChatNtf>(() => new PVPLobbyChatNtf());

	private UnknownFieldSet _unknownFields;

	public const int ChatInfoFieldNumber = 4;

	private ProChatInfo ChatInfo_;

	public const int RoomIdFieldNumber = 5;

	private int RoomId_;

	public const int SendUserIdFieldNumber = 6;

	private string SendUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyChatNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProChatInfo ChatInfo
	{
		get
		{
			return ChatInfo_;
		}
		set
		{
			ChatInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoomId
	{
		get
		{
			return RoomId_;
		}
		set
		{
			RoomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SendUserId
	{
		get
		{
			return SendUserId_;
		}
		set
		{
			SendUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public PVPLobbyChatNtf()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyChatNtf(PVPLobbyChatNtf p1)
		: this()
	{
		ChatInfo_ = ((p1.ChatInfo_ != null) ? p1.ChatInfo_.Clone() : null);
		RoomId_ = p1.RoomId_;
		SendUserId_ = p1.SendUserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyChatNtf Clone()
	{
		return new PVPLobbyChatNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PVPLobbyChatNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyChatNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(ChatInfo, p1.ChatInfo))
		{
			return false;
		}
		if (RoomId != p1.RoomId)
		{
			return false;
		}
		if (SendUserId != p1.SendUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChatInfo_ != null)
		{
			num ^= ChatInfo.GetHashCode();
		}
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		if (SendUserId.Length != 0)
		{
			num ^= SendUserId.GetHashCode();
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
		if (ChatInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(ChatInfo);
		}
		if (RoomId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RoomId);
		}
		if (SendUserId.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(SendUserId);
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
		if (ChatInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChatInfo);
		}
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		if (SendUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SendUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyChatNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ChatInfo_ != null)
		{
			if (ChatInfo_ == null)
			{
				ChatInfo_ = new ProChatInfo();
			}
			ChatInfo.MergeFrom(p1.ChatInfo);
		}
		if (p1.RoomId != 0)
		{
			RoomId = p1.RoomId;
		}
		if (p1.SendUserId.Length != 0)
		{
			SendUserId = p1.SendUserId;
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
			case 34u:
				if (ChatInfo_ == null)
				{
					ChatInfo_ = new ProChatInfo();
				}
				p1.ReadMessage(ChatInfo_);
				break;
			case 40u:
				RoomId = p1.ReadInt32();
				break;
			case 50u:
				SendUserId = p1.ReadString();
				break;
			}
		}
	}
}
