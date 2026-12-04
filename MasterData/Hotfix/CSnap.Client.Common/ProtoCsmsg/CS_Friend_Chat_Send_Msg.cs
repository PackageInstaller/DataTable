using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class CS_Friend_Chat_Send_Msg : IMessage<CS_Friend_Chat_Send_Msg>, IMessage, IEquatable<CS_Friend_Chat_Send_Msg>, IDeepCloneable<CS_Friend_Chat_Send_Msg>
{
	private static readonly MessageParser<CS_Friend_Chat_Send_Msg> _parser = new MessageParser<CS_Friend_Chat_Send_Msg>(() => new CS_Friend_Chat_Send_Msg());

	private UnknownFieldSet _unknownFields;

	public const int ToUidFieldNumber = 1;

	private uint toUid_;

	public const int MsgDetailFieldNumber = 2;

	private ChatMsgContent msgDetail_;

	public const int InvalidParseCodeFieldNumber = 4;

	private ErrorCode invalidParseCode_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_Friend_Chat_Send_Msg> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint ToUid
	{
		get
		{
			return toUid_;
		}
		set
		{
			toUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChatMsgContent MsgDetail
	{
		get
		{
			return msgDetail_;
		}
		set
		{
			msgDetail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ErrorCode InvalidParseCode
	{
		get
		{
			return invalidParseCode_;
		}
		set
		{
			invalidParseCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_Friend_Chat_Send_Msg()
	{
	}

	[DebuggerNonUserCode]
	public CS_Friend_Chat_Send_Msg(CS_Friend_Chat_Send_Msg other)
		: this()
	{
		toUid_ = other.toUid_;
		msgDetail_ = ((other.msgDetail_ != null) ? other.msgDetail_.Clone() : null);
		invalidParseCode_ = other.invalidParseCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_Friend_Chat_Send_Msg Clone()
	{
		return new CS_Friend_Chat_Send_Msg(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_Friend_Chat_Send_Msg);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_Friend_Chat_Send_Msg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ToUid != other.ToUid)
		{
			return false;
		}
		if (!object.Equals(MsgDetail, other.MsgDetail))
		{
			return false;
		}
		if (InvalidParseCode != other.InvalidParseCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ToUid != 0)
		{
			num ^= ToUid.GetHashCode();
		}
		if (msgDetail_ != null)
		{
			num ^= MsgDetail.GetHashCode();
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			num ^= InvalidParseCode.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (ToUid != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(ToUid);
		}
		if (msgDetail_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(MsgDetail);
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			output.WriteRawTag(32);
			output.WriteEnum((int)InvalidParseCode);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ToUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ToUid);
		}
		if (msgDetail_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MsgDetail);
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InvalidParseCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_Friend_Chat_Send_Msg other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ToUid != 0)
		{
			ToUid = other.ToUid;
		}
		if (other.msgDetail_ != null)
		{
			if (msgDetail_ == null)
			{
				MsgDetail = new ChatMsgContent();
			}
			MsgDetail.MergeFrom(other.MsgDetail);
		}
		if (other.InvalidParseCode != ErrorCode.Success)
		{
			InvalidParseCode = other.InvalidParseCode;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ToUid = input.ReadUInt32();
				break;
			case 18u:
				if (msgDetail_ == null)
				{
					MsgDetail = new ChatMsgContent();
				}
				input.ReadMessage(MsgDetail);
				break;
			case 32u:
				InvalidParseCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
