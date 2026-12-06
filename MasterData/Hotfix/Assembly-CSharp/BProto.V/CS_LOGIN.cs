using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V;

public sealed class CS_LOGIN : IMessage<CS_LOGIN>, IMessage, IEquatable<CS_LOGIN>, IDeepCloneable<CS_LOGIN>
{
	private static readonly MessageParser<CS_LOGIN> _parser = new MessageParser<CS_LOGIN>(() => new CS_LOGIN());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private int userId_;

	public const int LineNoFieldNumber = 2;

	private int lineNo_;

	public const int SessionIdFieldNumber = 3;

	private string sessionId_ = "";

	public const int TokenFieldNumber = 4;

	private string token_ = "";

	public const int AntiAddiFieldNumber = 5;

	private int antiAddi_;

	public const int DeviceIDFieldNumber = 13;

	private string deviceID_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<CS_LOGIN> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BProtoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LineNo
	{
		get
		{
			return lineNo_;
		}
		set
		{
			lineNo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SessionId
	{
		get
		{
			return sessionId_;
		}
		set
		{
			sessionId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Token
	{
		get
		{
			return token_;
		}
		set
		{
			token_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int AntiAddi
	{
		get
		{
			return antiAddi_;
		}
		set
		{
			antiAddi_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DeviceID
	{
		get
		{
			return deviceID_;
		}
		set
		{
			deviceID_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CS_LOGIN()
	{
	}

	[DebuggerNonUserCode]
	public CS_LOGIN(CS_LOGIN other)
		: this()
	{
		userId_ = other.userId_;
		lineNo_ = other.lineNo_;
		sessionId_ = other.sessionId_;
		token_ = other.token_;
		antiAddi_ = other.antiAddi_;
		deviceID_ = other.deviceID_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_LOGIN Clone()
	{
		return new CS_LOGIN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_LOGIN);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_LOGIN other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (LineNo != other.LineNo)
		{
			return false;
		}
		if (SessionId != other.SessionId)
		{
			return false;
		}
		if (Token != other.Token)
		{
			return false;
		}
		if (AntiAddi != other.AntiAddi)
		{
			return false;
		}
		if (DeviceID != other.DeviceID)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (LineNo != 0)
		{
			num ^= LineNo.GetHashCode();
		}
		if (SessionId.Length != 0)
		{
			num ^= SessionId.GetHashCode();
		}
		if (Token.Length != 0)
		{
			num ^= Token.GetHashCode();
		}
		if (AntiAddi != 0)
		{
			num ^= AntiAddi.GetHashCode();
		}
		if (DeviceID.Length != 0)
		{
			num ^= DeviceID.GetHashCode();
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
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(UserId);
		}
		if (LineNo != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(LineNo);
		}
		if (SessionId.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(SessionId);
		}
		if (Token.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(Token);
		}
		if (AntiAddi != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(AntiAddi);
		}
		if (DeviceID.Length != 0)
		{
			output.WriteRawTag(106);
			output.WriteString(DeviceID);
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
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UserId);
		}
		if (LineNo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LineNo);
		}
		if (SessionId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SessionId);
		}
		if (Token.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Token);
		}
		if (AntiAddi != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AntiAddi);
		}
		if (DeviceID.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DeviceID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_LOGIN other)
	{
		if (other != null)
		{
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			if (other.LineNo != 0)
			{
				LineNo = other.LineNo;
			}
			if (other.SessionId.Length != 0)
			{
				SessionId = other.SessionId;
			}
			if (other.Token.Length != 0)
			{
				Token = other.Token;
			}
			if (other.AntiAddi != 0)
			{
				AntiAddi = other.AntiAddi;
			}
			if (other.DeviceID.Length != 0)
			{
				DeviceID = other.DeviceID;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				UserId = input.ReadInt32();
				break;
			case 16u:
				LineNo = input.ReadInt32();
				break;
			case 26u:
				SessionId = input.ReadString();
				break;
			case 34u:
				Token = input.ReadString();
				break;
			case 40u:
				AntiAddi = input.ReadInt32();
				break;
			case 106u:
				DeviceID = input.ReadString();
				break;
			}
		}
	}
}
