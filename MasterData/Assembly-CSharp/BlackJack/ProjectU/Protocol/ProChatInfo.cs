using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChatInfo : IMessage<ProChatInfo>, IMessage, IEquatable<ProChatInfo>, IDeepCloneable<ProChatInfo>
{
	private static readonly MessageParser<ProChatInfo> _parser = new MessageParser<ProChatInfo>(() => new ProChatInfo());

	private UnknownFieldSet _unknownFields;

	public const int ChatSrcTypeFieldNumber = 1;

	private int ChatSrcType_;

	public const int ChatContentTypeFieldNumber = 2;

	private int ChatContentType_;

	public const int ProPlayerInfoFieldNumber = 3;

	private ProUserSummary ProPlayerInfo_;

	public const int SendTimeFieldNumber = 4;

	private long SendTime_;

	public const int ContentFieldNumber = 5;

	private ProChatCententInfo Content_;

	[DebuggerNonUserCode]
	public static MessageParser<ProChatInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ChatSrcType
	{
		get
		{
			return ChatSrcType_;
		}
		set
		{
			ChatSrcType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChatContentType
	{
		get
		{
			return ChatContentType_;
		}
		set
		{
			ChatContentType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProUserSummary ProPlayerInfo
	{
		get
		{
			return ProPlayerInfo_;
		}
		set
		{
			ProPlayerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SendTime
	{
		get
		{
			return SendTime_;
		}
		set
		{
			SendTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatCententInfo Content
	{
		get
		{
			return Content_;
		}
		set
		{
			Content_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProChatInfo(ProChatInfo _1)
		: this()
	{
		ChatSrcType_ = _1.ChatSrcType_;
		ChatContentType_ = _1.ChatContentType_;
		ProPlayerInfo_ = ((_1.ProPlayerInfo_ != null) ? _1.ProPlayerInfo_.Clone() : null);
		SendTime_ = _1.SendTime_;
		Content_ = ((_1.Content_ != null) ? _1.Content_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatInfo Clone()
	{
		return new ProChatInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProChatInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ChatSrcType != _1.ChatSrcType)
		{
			return false;
		}
		if (ChatContentType != _1.ChatContentType)
		{
			return false;
		}
		if (!object.Equals(ProPlayerInfo, _1.ProPlayerInfo))
		{
			return false;
		}
		if (SendTime != _1.SendTime)
		{
			return false;
		}
		if (!object.Equals(Content, _1.Content))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChatSrcType != 0)
		{
			num ^= ChatSrcType.GetHashCode();
		}
		if (ChatContentType != 0)
		{
			num ^= ChatContentType.GetHashCode();
		}
		if (ProPlayerInfo_ != null)
		{
			num ^= ProPlayerInfo.GetHashCode();
		}
		if (SendTime != 0L)
		{
			num ^= SendTime.GetHashCode();
		}
		if (Content_ != null)
		{
			num ^= Content.GetHashCode();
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
		if (ChatSrcType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ChatSrcType);
		}
		if (ChatContentType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ChatContentType);
		}
		if (ProPlayerInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(ProPlayerInfo);
		}
		if (SendTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(SendTime);
		}
		if (Content_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(Content);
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
		if (ChatSrcType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChatSrcType);
		}
		if (ChatContentType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChatContentType);
		}
		if (ProPlayerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ProPlayerInfo);
		}
		if (SendTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SendTime);
		}
		if (Content_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Content);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProChatInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ChatSrcType != 0)
		{
			ChatSrcType = _1.ChatSrcType;
		}
		if (_1.ChatContentType != 0)
		{
			ChatContentType = _1.ChatContentType;
		}
		if (_1.ProPlayerInfo_ != null)
		{
			if (ProPlayerInfo_ == null)
			{
				ProPlayerInfo_ = new ProUserSummary();
			}
			ProPlayerInfo.MergeFrom(_1.ProPlayerInfo);
		}
		if (_1.SendTime != 0L)
		{
			SendTime = _1.SendTime;
		}
		if (_1.Content_ != null)
		{
			if (Content_ == null)
			{
				Content_ = new ProChatCententInfo();
			}
			Content.MergeFrom(_1.Content);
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
				ChatSrcType = _1.ReadInt32();
				break;
			case 16u:
				ChatContentType = _1.ReadInt32();
				break;
			case 26u:
				if (ProPlayerInfo_ == null)
				{
					ProPlayerInfo_ = new ProUserSummary();
				}
				_1.ReadMessage(ProPlayerInfo_);
				break;
			case 32u:
				SendTime = _1.ReadInt64();
				break;
			case 42u:
				if (Content_ == null)
				{
					Content_ = new ProChatCententInfo();
				}
				_1.ReadMessage(Content_);
				break;
			}
		}
	}
}
