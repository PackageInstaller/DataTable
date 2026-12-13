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
	public PVPLobbyChatNtf(PVPLobbyChatNtf _1)
		: this()
	{
		ChatInfo_ = ((_1.ChatInfo_ != null) ? _1.ChatInfo_.Clone() : null);
		RoomId_ = _1.RoomId_;
		SendUserId_ = _1.SendUserId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyChatNtf Clone()
	{
		return new PVPLobbyChatNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyChatNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyChatNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(ChatInfo, _1.ChatInfo))
		{
			return false;
		}
		if (RoomId != _1.RoomId)
		{
			return false;
		}
		if (SendUserId != _1.SendUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ChatInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(ChatInfo);
		}
		if (RoomId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RoomId);
		}
		if (SendUserId.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(SendUserId);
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
	public void MergeFrom(PVPLobbyChatNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ChatInfo_ != null)
		{
			if (ChatInfo_ == null)
			{
				ChatInfo_ = new ProChatInfo();
			}
			ChatInfo.MergeFrom(_1.ChatInfo);
		}
		if (_1.RoomId != 0)
		{
			RoomId = _1.RoomId;
		}
		if (_1.SendUserId.Length != 0)
		{
			SendUserId = _1.SendUserId;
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
			case 34u:
				if (ChatInfo_ == null)
				{
					ChatInfo_ = new ProChatInfo();
				}
				_1.ReadMessage(ChatInfo_);
				break;
			case 40u:
				RoomId = _1.ReadInt32();
				break;
			case 50u:
				SendUserId = _1.ReadString();
				break;
			}
		}
	}
}
