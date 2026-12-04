using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_Friend_Chat_Send_Msg : IMessage<SC_Friend_Chat_Send_Msg>, IMessage, IEquatable<SC_Friend_Chat_Send_Msg>, IDeepCloneable<SC_Friend_Chat_Send_Msg>
{
	private static readonly MessageParser<SC_Friend_Chat_Send_Msg> _parser = new MessageParser<SC_Friend_Chat_Send_Msg>(() => new SC_Friend_Chat_Send_Msg());

	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 1;

	private int errCode_;

	public const int ToUidFieldNumber = 2;

	private uint toUid_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_Friend_Chat_Send_Msg> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
		}
	}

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
	public SC_Friend_Chat_Send_Msg()
	{
	}

	[DebuggerNonUserCode]
	public SC_Friend_Chat_Send_Msg(SC_Friend_Chat_Send_Msg other)
		: this()
	{
		errCode_ = other.errCode_;
		toUid_ = other.toUid_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_Friend_Chat_Send_Msg Clone()
	{
		return new SC_Friend_Chat_Send_Msg(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_Friend_Chat_Send_Msg);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_Friend_Chat_Send_Msg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
		}
		if (ToUid != other.ToUid)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrCode != 0)
		{
			num ^= ErrCode.GetHashCode();
		}
		if (ToUid != 0)
		{
			num ^= ToUid.GetHashCode();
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
		if (ErrCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrCode);
		}
		if (ToUid != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(ToUid);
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
		if (ErrCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrCode);
		}
		if (ToUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ToUid);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_Friend_Chat_Send_Msg other)
	{
		if (other != null)
		{
			if (other.ErrCode != 0)
			{
				ErrCode = other.ErrCode;
			}
			if (other.ToUid != 0)
			{
				ToUid = other.ToUid;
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
				ErrCode = input.ReadInt32();
				break;
			case 16u:
				ToUid = input.ReadUInt32();
				break;
			}
		}
	}
}
