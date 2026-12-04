using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_TickRoomMember : IMessage<SC_TickRoomMember>, IMessage, IEquatable<SC_TickRoomMember>, IDeepCloneable<SC_TickRoomMember>
{
	private static readonly MessageParser<SC_TickRoomMember> _parser = new MessageParser<SC_TickRoomMember>(() => new SC_TickRoomMember());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int UserIdFieldNumber = 2;

	private ulong userId_;

	public const int DisallowEnterFieldNumber = 3;

	private bool disallowEnter_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_TickRoomMember> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong UserId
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
	public bool DisallowEnter
	{
		get
		{
			return disallowEnter_;
		}
		set
		{
			disallowEnter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_TickRoomMember()
	{
	}

	[DebuggerNonUserCode]
	public SC_TickRoomMember(SC_TickRoomMember other)
		: this()
	{
		errorCode_ = other.errorCode_;
		userId_ = other.userId_;
		disallowEnter_ = other.disallowEnter_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_TickRoomMember Clone()
	{
		return new SC_TickRoomMember(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_TickRoomMember);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_TickRoomMember other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (DisallowEnter != other.DisallowEnter)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (UserId != 0L)
		{
			num ^= UserId.GetHashCode();
		}
		if (DisallowEnter)
		{
			num ^= DisallowEnter.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (UserId != 0L)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(UserId);
		}
		if (DisallowEnter)
		{
			output.WriteRawTag(24);
			output.WriteBool(DisallowEnter);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (UserId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(UserId);
		}
		if (DisallowEnter)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_TickRoomMember other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.UserId != 0L)
			{
				UserId = other.UserId;
			}
			if (other.DisallowEnter)
			{
				DisallowEnter = other.DisallowEnter;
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
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				UserId = input.ReadUInt64();
				break;
			case 24u:
				DisallowEnter = input.ReadBool();
				break;
			}
		}
	}
}
